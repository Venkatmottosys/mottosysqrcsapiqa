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
        public DbSet<ModuleChangeStatus> ModuleChangeStatuses { get; set; }
        public DbSet<ChangeStatusHistory> ChangeStatusHistories { get; set; }
        public DbSet<LabelGenerationDetails> LabelGenerationDetails { get; set; }
        public DbSet<RequestNumberFormat> RequestNumberFormats { get; set; }
        public DbSet<LabelActivityHistory> LabelActivityHistories { get; set; }
        public DbSet<LabelGenerationRequest> LabelGenerationRequests { get; set; }
        public DbSet<LabelGenerationRequestItem> LabelGenerationRequestItems { get; set; }
        public DbSet<QRCodeMapping> QRCodeMappings { get; set; }
        public DbSet<LabelGenerationQrCodeMapping> LabelGenerationQrCodeMapping { get; set; }
        public DbSet<LabelInventory> LabelInventories { get; set; }
        public DbSet<LabelPrintReconciliationRegister> LabelPrintReconciliationRegisters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UTC DateTime converter for all DateTime properties
            var utcConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>(
                v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v, DateTimeKind.Utc),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            var nullableUtcConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime?, DateTime?>(
                v => v.HasValue ? (v.Value.Kind == DateTimeKind.Utc ? v.Value : DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)) : v,
                v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

            // Apply UTC converter to all DateTime properties
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime))
                    {
                        property.SetValueConverter(utcConverter);
                    }
                    else if (property.ClrType == typeof(DateTime?))
                    {
                        property.SetValueConverter(nullableUtcConverter);
                    }
                }
            }

            // Configure table names
            modelBuilder.Entity<LabelType>().ToTable("label_types", "label");
            modelBuilder.Entity<LabelTitle>().ToTable("label_titles");
            modelBuilder.Entity<Application>().ToTable("applications");
            var intListConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<List<int>, string>(
            v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
            v => System.Text.Json.JsonSerializer.Deserialize<List<int>>(v, (System.Text.Json.JsonSerializerOptions?)null)!
            );

            modelBuilder.Entity<QRCodeMapping>()
                .Property(e => e.ItemReferenceIDs)
                .HasConversion(intListConverter)
                .HasColumnType("jsonb");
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
            modelBuilder.Entity<LabelInventory>().ToTable("label_inventory", "label");
            modelBuilder.Entity<LabelPrintReconciliationRegister>().ToTable("label_print_reconciliation_register", "label");

            // Configure relationships
            modelBuilder.Entity<LabelPrintReconciliationRegister>()
                .HasOne(x => x.LabelInventory)
                .WithMany()
                .HasForeignKey(x => x.LabelInventoryId);

            modelBuilder.Entity<DataSourceApplications>()
            .HasAlternateKey(a => a.AppCode); // Make AppCode a principal key (not just PK)
        }
    }
}
