using Microsoft.EntityFrameworkCore;
using TailorShopManage.Models;

namespace TailorShopManage.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Worker> Workers { get; set; } = null!;
        public DbSet<WorkStage> WorkStages { get; set; } = null!;
        public DbSet<WorkerTask> WorkerTasks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Worker entity
            modelBuilder.Entity<Worker>()
                .HasKey(w => w.Id);

            modelBuilder.Entity<Worker>()
                .HasIndex(w => w.Code)
                .IsUnique();

            modelBuilder.Entity<Worker>()
                .Property(w => w.FullName)
                .IsRequired()
                .HasMaxLength(200);

            // Configure WorkStage entity
            modelBuilder.Entity<WorkStage>()
                .HasKey(ws => ws.Id);

            modelBuilder.Entity<WorkStage>()
                .HasIndex(ws => ws.Code)
                .IsUnique();

            modelBuilder.Entity<WorkStage>()
                .Property(ws => ws.StageName)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<WorkStage>()
                .Property(ws => ws.UnitPrice)
                .HasPrecision(18, 2);

            // Configure WorkerTask entity
            modelBuilder.Entity<WorkerTask>()
                .HasKey(wt => wt.Id);

            modelBuilder.Entity<WorkerTask>()
                .Property(wt => wt.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WorkerTask>()
                .Property(wt => wt.TotalAmount)
                .HasPrecision(18, 2);

            // Foreign Keys
            modelBuilder.Entity<WorkerTask>()
                .HasOne(wt => wt.Worker)
                .WithMany(w => w.WorkerTasks)
                .HasForeignKey(wt => wt.WorkerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WorkerTask>()
                .HasOne(wt => wt.WorkStage)
                .WithMany(ws => ws.WorkerTasks)
                .HasForeignKey(wt => wt.WorkStageId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Workers
            modelBuilder.Entity<Worker>().HasData(
                new Worker
                {
                    Id = 1,
                    Code = "NV001",
                    FullName = "Nguyễn Văn A",
                    Phone = "0912345678",
                    Email = "nvana@email.com",
                    Address = "123 Nguyễn Hữu Cảnh, Bình Thạnh, TP.HCM",
                    HireDate = new DateTime(2023, 1, 15),
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Worker
                {
                    Id = 2,
                    Code = "NV002",
                    FullName = "Trần Thị B",
                    Phone = "0913456789",
                    Email = "nvanb@email.com",
                    Address = "456 Phan Xích Long, Phú Nhuận, TP.HCM",
                    HireDate = new DateTime(2023, 3, 20),
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new Worker
                {
                    Id = 3,
                    Code = "NV003",
                    FullName = "Lê Văn C",
                    Phone = "0914567890",
                    Email = "nvanc@email.com",
                    Address = "789 Đường Láng, Đống Đa, Hà Nội",
                    HireDate = new DateTime(2023, 6, 10),
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            );

            // Seed WorkStages
            modelBuilder.Entity<WorkStage>().HasData(
                new WorkStage
                {
                    Id = 1,
                    Code = "CS001",
                    StageName = "Cắt vải",
                    UnitPrice = 5000,
                    Description = "Công đoạn cắt vải theo mẫu",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new WorkStage
                {
                    Id = 2,
                    Code = "CS002",
                    StageName = "May cơ bản",
                    UnitPrice = 8000,
                    Description = "Công đoạn may các đường chính",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new WorkStage
                {
                    Id = 3,
                    Code = "CS003",
                    StageName = "Khóa khâu",
                    UnitPrice = 3000,
                    Description = "Công đoạn khóa khâu",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new WorkStage
                {
                    Id = 4,
                    Code = "CS004",
                    StageName = "Ủi quần áo",
                    UnitPrice = 4000,
                    Description = "Công đoạn ủi và hoàn thiện",
                    IsActive = true,
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            );

            // Seed WorkerTasks
            modelBuilder.Entity<WorkerTask>().HasData(
                new WorkerTask
                {
                    Id = 1,
                    WorkerId = 1,
                    WorkStageId = 1,
                    WorkDate = new DateTime(2024, 1, 15),
                    Quantity = 10,
                    UnitPrice = 5000,
                    TotalAmount = 50000,
                    Notes = "Cắt vải cho áo sơ mi",
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new WorkerTask
                {
                    Id = 2,
                    WorkerId = 1,
                    WorkStageId = 2,
                    WorkDate = new DateTime(2024, 1, 16),
                    Quantity = 8,
                    UnitPrice = 8000,
                    TotalAmount = 64000,
                    Notes = "May cơ bản áo sơ mi",
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new WorkerTask
                {
                    Id = 3,
                    WorkerId = 2,
                    WorkStageId = 3,
                    WorkDate = new DateTime(2024, 1, 15),
                    Quantity = 15,
                    UnitPrice = 3000,
                    TotalAmount = 45000,
                    Notes = "Khóa khâu",
                    CreatedDate = new DateTime(2024, 1, 1)
                },
                new WorkerTask
                {
                    Id = 4,
                    WorkerId = 3,
                    WorkStageId = 4,
                    WorkDate = new DateTime(2024, 1, 17),
                    Quantity = 12,
                    UnitPrice = 4000,
                    TotalAmount = 48000,
                    Notes = "Ủi quần áo hoàn thiện",
                    CreatedDate = new DateTime(2024, 1, 1)
                }
            );
        }
    }
}
