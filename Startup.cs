using ContentStorageService.Repository;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Repository;
using Service;
using System.Text;

namespace ContentStorageService
{
    public class Startup
    {
        public static void ConfigurationServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddHttpClient();

            services.AddScoped<ILabelDetailsService, LabelDetailsService>();
            services.AddScoped<ILabelAssignmentService, LabelAssignmentService>();
            services.AddScoped<ICommonMethodsService, CommonMethodsService>();
            services.AddScoped<IRequestBaseService, RequestBaseRepository>();
            services.AddScoped<IApprovalService, ApprovalRepository>();
            services.AddScoped<IDataSourceService, DataSourceRepository>();
            services.AddScoped<ILabelGeneratorService, LabelGeneratorRepository>();
            services.AddScoped<IPDFGeneratorService, PDFGeneratorRepository>();
            services.AddScoped<ILabelPrintHistoryService, LabelPrintHistoryRepository>();
            services.AddScoped<IQRCodeGeneratorService, QRCodeGeneratorRepository>();
            services.AddScoped<ILabelGenerationService, LabelGenerationRepository>();
            services.AddScoped<IQRScanService, QRScanRepository>();
            services.AddScoped<IChangeStatusService, ChangeStatusRepository>();
            services.AddScoped<ILabelInventoryService, LabelInventoryRepository>();
            services.AddScoped<IConfirmationService, ConfirmationRepository>();
            services.AddHttpClient();
            //services.AddScoped<IHttpMethodsService, HttpMethodsService>();
        }

        //public static void ConfigureAutoMapper(IServiceCollection services)
        //{
        //    var mappingConfig = new MapperConfiguration(mc =>
        //    {
        //        mc.AddProfile(new AutoMappingProfile());
        //    });
        //    IMapper mapper = mappingConfig.CreateMapper();
        //    services.AddSingleton(mapper);
        //}

        public static void ConfigureTokenServices(IServiceCollection services)
        {
            var key = Encoding.ASCII.GetBytes("QMJIDuoKeOBN1y3NWw2K53PfFtwrVdE9vBV0edBUr2iyGEeTTQCBQnqwLewRZ8IJrhsd4ODZ2bvYjDlj76gLLVpgKZ0p2k99YBdND0JyICZFMFnbdA7jCkSvb4U5RZiu8nlhwrha04kckNt6sjPlGcxWgTBZEgijFI8cnlTSojmoPEGP2RydGvUPhAPLlbWxaCO0zog51HiJpJbx1HfIVfF7hxh6lEowTmkyqWwfmNVzgqNLT2MMbbN33WOgqsHf7bSNBl8ZRpKZz7CYWRP47n6YW8rmMzmZZ2GaIr903OVZuGu9jw4dKR3qzOQ8nvEOJ3ufvG1BMSeHpoRcIwM7c4aIsZxAaifNLsZtiuUq1TnPDQZkUyFKK6HAyrBO7iCf9Gq9CSQuT0t4sAVnZva0ysYlEh3QxtqQmseHSU5Hz5Fz5ZMLa66AYYEOp4cWJjUoA4ikFSA2v1o615DCC5tmxcpKjGUdmeeuSYsetaWLkgPhrtDxJ8HDR8p92ciRFz1V");

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {

                        var IsAuthenticated = context.Principal.Identity.IsAuthenticated;

                        if (!IsAuthenticated)
                        {
                            // return unauthorized if user no longer exists
                            context.Fail("Unauthorized");
                        }
                        else if (DateTimeUtility.CurrentDateTime > context.Properties.ExpiresUtc)
                        {
                            // return TokenExpired if user token expires
                            context.Fail("TokenExpired");
                        }
                        else
                        {
                            //context.HttpContext.User.Identities = context.Principal.Identities;
                            context.Success();
                        }

                        return Task.CompletedTask;
                    }
                };
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true
                };
            });

        }

        public class DateTimeUtility
        {
            public static DateTime CurrentDateTime
            {
                get
                {
                    return DateTime.UtcNow;
                }
            }
        }
    }
}
