
using AlBattanaUniversity.Models;
using Microsoft.EntityFrameworkCore;

namespace AlBattanaUniversity.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<StudentProject> StudentProjects { get; set; }
        public DbSet<StaffCategory> StaffCategories { get; set; }
        public DbSet<StaffMember> StaffMembers { get; set; }
        public DbSet<AdminAccount> AdminAccounts { get; set; }
        public DbSet<AcademicProgram> AcademicPrograms { get; set; }
        public DbSet<GalleryImage> GalleryImages { get; set; }
        public DbSet<NewsAndAnnouncement> NewsAndAnnouncements { get; set; }
        public DbSet<NewsImage> NewsImages { get; set; }
        public DbSet<AdmissionContent> AdmissionContents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Staff Categories
            modelBuilder.Entity<StaffCategory>(entity =>
            {
                entity.ToTable("StaffCategories");
                entity.HasKey(e => e.CategoryID);

                entity.Property(e => e.CategoryName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(e => e.CategoryName)
                    .IsUnique();
            });

            // Student Projects
            modelBuilder.Entity<StudentProject>(entity =>
            {
                entity.ToTable("StudentProjects");
                entity.HasKey(e => e.ProjectID);

                entity.Property(e => e.ProjectName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.StudentNames).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
            });
            modelBuilder.Entity<GalleryImage>(entity =>
            {
                entity.ToTable("GalleryImages");

                entity.HasKey(e => e.ImageID);

                entity.Property(e => e.ImageTitle)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Description);

                entity.Property(e => e.ImagePath)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
            });

            // Staff Members
            modelBuilder.Entity<StaffMember>(entity =>
            {
                entity.ToTable("StaffMembers");
                entity.HasKey(e => e.MemberID);

                entity.Property(e => e.FullName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.HasOne(e => e.Category)
                    .WithMany(c => c.StaffMembers)
                    .HasForeignKey(e => e.CategoryID)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // Admin Account
            modelBuilder.Entity<AdminAccount>(entity =>
            {
                entity.ToTable("AdminAccount");
                entity.HasKey(e => e.AccountID);

                entity.Property(e => e.Username)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(e => e.Username)
                    .IsUnique();

                entity.Property(e => e.PasswordHash)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(e => e.FullName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
            });

            // Academic Programs
            modelBuilder.Entity<AcademicProgram>(entity =>
            {
                entity.ToTable("AcademicPrograms");
                entity.HasKey(e => e.ProgramID);

                entity.Property(e => e.ProgramName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Degree)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.ProgramDuration)
                    .HasMaxLength(100);

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                modelBuilder.Entity<NewsAndAnnouncement>(entity =>
                {
                    entity.ToTable("NewsAndAnnouncements");

                    entity.HasKey(e => e.NewsID);

                    entity.Property(e => e.Title)
                        .HasMaxLength(200)
                        .IsRequired();

                    entity.Property(e => e.Content)
                        .IsRequired();

                    entity.Property(e => e.NewsType)
                        .HasMaxLength(50)
                        .IsRequired();

                    entity.Property(e => e.ImagePath)
                        .HasMaxLength(500);

                    entity.Property(e => e.IsPublished)
                        .HasDefaultValue(true);

                    entity.Property(e => e.CreatedAt)
                        .HasDefaultValueSql("GETDATE()");
                });
                modelBuilder.Entity<NewsImage>(entity =>
                {
                    entity.ToTable("NewsImages");

                    entity.HasKey(e => e.ImageID);

                    entity.Property(e => e.ImagePath)
                        .HasMaxLength(500)
                        .IsRequired();

                    entity.Property(e => e.CreatedAt)
                        .HasDefaultValueSql("GETDATE()");

                    entity.HasOne(e => e.News)
                        .WithMany()
                        .HasForeignKey(e => e.NewsID)
                        .OnDelete(DeleteBehavior.Cascade);
                });
                modelBuilder.Entity<AdmissionContent>(entity =>
                {
                    entity.ToTable("AdmissionContents");

                    entity.HasKey(e => e.AdmissionID);

                    entity.Property(e => e.SectionType)
                        .HasMaxLength(50)
                        .IsRequired();

                    entity.Property(e => e.Title)
                        .HasMaxLength(200)
                        .IsRequired();

                    entity.Property(e => e.Content)
                        .IsRequired();

                    entity.Property(e => e.DisplayOrder)
                        .HasDefaultValue(0);

                    entity.Property(e => e.IsPublished)
                        .HasDefaultValue(true);

                    entity.Property(e => e.CreatedAt)
                        .HasDefaultValueSql("GETDATE()");
                });
            });
        }
    }
}
