using ContentStorageService.DBModels;
using Microsoft.EntityFrameworkCore;

namespace ContentStorageService.DbContext
{
    public class AppDBContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options)
         : base(options)
        {
        }


        public DbSet<LabelType> LabelTypes { get; set; }
        public DbSet<LabelTitle> LabelTitles { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<LabelGenerationEvent> LabelGenerationEvents { get; set; }
        public DbSet<LabelAssignmentHistory> LabelAssignmentHistories { get; set; }
        public DbSet<LabelDetails> LabelDetails { get; set; }

        public DbSet<Status> Status { get; set; }
        
        public DbSet<Category> Categories { get; set; }
        
        public DbSet<CategoryItem> CategoryItems { get; set; }
        
        public DbSet<Plant> Plants { get; set; }

        public DbSet<RequestBasicInfo> RequestBasicInfos { get; set; }

        public DbSet<ToDoList> ToDoLists { get; set; }

        public DbSet<LabelMetaData> LabelMetaData { get; set; }

        public DbSet<DataSourceApplications> DataSourceApplications { get; set; }
        public DbSet<DataSourceModules> DataSourceModules { get; set; }
        public DbSet<TableDataSources> TableDataSources { get; set; }
        public DbSet<LabelGenerationRegister> LabelGenerationRegisters { get; set; }
        public DbSet<LabelGenerationDetails> LabelGenerationDetails { get; set; }
        public DbSet<RequestNumberFormat> RequestNumberFormats { get; set; }
        public DbSet<LabelActivityHistory> LabelActivityHistories { get; set; }
        public DbSet<LabelGenerationRequest> LabelGenerationRequests { get; set; }
        public DbSet<LabelGenerationRequestItem> LabelGenerationRequestItems { get; set; }
        public DbSet<QRCodeMapping> QRCodeMappings { get; set; }
        public DbSet<LabelGenerationQrCodeMapping> LabelGenerationQrCodeMapping { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure table names
            modelBuilder.Entity<LabelType>().ToTable("label_types", "label");
            modelBuilder.Entity<LabelTitle>().ToTable("label_titles");
            modelBuilder.Entity<Application>().ToTable("applications");
            modelBuilder.Entity<Module>().ToTable("modules");
            modelBuilder.Entity<Component>().ToTable("components");
            modelBuilder.Entity<LabelGenerationEvent>().ToTable("label_generation_events");
            modelBuilder.Entity<LabelAssignmentHistory>().ToTable("label_assignment_histories", "label");
            modelBuilder.Entity<LabelDetails>().ToTable("label_details", "label");
            modelBuilder.Entity<Status>().ToTable("status_master", "root");
            modelBuilder.Entity<Plant>().ToTable("plants", "root");
            modelBuilder.Entity<RequestBasicInfo>().ToTable("requestBasicInfo", "usr");
            modelBuilder.Entity<ToDoList>().ToTable("to_do_list", "usr");
            modelBuilder.Entity<LabelMetaData>().ToTable("label_metadata", "label");
            modelBuilder.Entity<DataSourceApplications>().ToTable("data_source_applications", "root");
            modelBuilder.Entity<DataSourceModules>().ToTable("data_source_modules", "root");
            modelBuilder.Entity<TableDataSources>().ToTable("table_data_sources", "root");
            modelBuilder.Entity<LabelGenerationRegister>().ToTable("label_generation_register", "label");
            modelBuilder.Entity<LabelGenerationDetails>().ToTable("label_generation_details", "label");
            modelBuilder.Entity<RequestNumberFormat>().ToTable("request_number_format", "label");
            modelBuilder.Entity<LabelGenerationRequest>().ToTable("label_generation_requests", "label");
            modelBuilder.Entity<LabelGenerationRequestItem>().ToTable("label_generation_request_items", "label");
            modelBuilder.Entity<QRCodeMapping>().ToTable("qr_code_mappings", "label");
            modelBuilder.Entity<LabelGenerationQrCodeMapping>().ToTable("label_generation_qr_code_mapping", "label");


            modelBuilder.Entity<DataSourceApplications>()
            .HasAlternateKey(a => a.AppCode); // Make AppCode a principal key (not just PK)
        }
    }
}
