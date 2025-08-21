using AutoMapper;
using ContentStorageService.Repository;
using ContentStorageService.Service;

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
    }
}
