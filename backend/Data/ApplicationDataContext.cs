using Microsoft.EntityFrameworkCore;
using RisVacationPlanning.Backend.Data.Entities;

namespace RisVacationPlanning.Backend.Data;

public sealed class ApplicationDataContext : DbContext
{
    public ApplicationDataContext(DbContextOptions<ApplicationDataContext> options)
        : base(options)
    {
    }

    public DbSet<SiteEntity> Sites => Set<SiteEntity>();
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<VacationRequestEntity> VacationRequests => Set<VacationRequestEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SiteEntity>(entity =>
        {
            entity.ToTable("sites");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasMaxLength(120)
                .IsRequired();

            entity.HasAlternateKey(e => e.Name)
                .HasName("sites_name_key");
        });

        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.ToTable("users", table =>
            {
                table.HasCheckConstraint(
                    "users_role_check",
                    "\"role\" IN ('HRSpecialist', 'Planner', 'Manager')");
            });

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(160)
                .IsRequired();
            entity.Property(e => e.Login)
                .HasColumnName("login")
                .HasMaxLength(80)
                .IsRequired();
            entity.Property(e => e.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(255)
                .IsRequired();
            entity.Property(e => e.Role)
                .HasColumnName("role")
                .HasMaxLength(30)
                .IsRequired();

            entity.HasAlternateKey(e => e.Login)
                .HasName("users_login_key");
        });

        modelBuilder.Entity<VacationRequestEntity>(entity =>
        {
            entity.ToTable("vacation_requests", table =>
            {
                table.HasCheckConstraint(
                    "vacation_requests_title_check",
                    "char_length(btrim(title)) BETWEEN 5 AND 80");

                table.HasCheckConstraint(
                    "vacation_requests_description_check",
                    "char_length(btrim(description)) BETWEEN 10 AND 500");

                table.HasCheckConstraint(
                    "vacation_requests_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            });

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Number)
                .HasColumnName("number")
                .HasMaxLength(20)
                .IsRequired();
            entity.Property(e => e.Title)
                .HasColumnName("title")
                .HasMaxLength(80)
                .IsRequired();
            entity.Property(e => e.Description)
                .HasColumnName("description")
                .HasMaxLength(500)
                .IsRequired();
            entity.Property(e => e.SiteId).HasColumnName("site_id");
            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasMaxLength(20).IsRequired();
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.CreatedByUserId)
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.AssigneeUserId)
                .HasColumnName("assignee_user_id");

            entity.HasAlternateKey(e => e.Number)
                .HasName("vacation_requests_number_key");

            entity.HasOne(e => e.Site)
                .WithMany(e => e.VacationRequests)
                .HasForeignKey(e => e.SiteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CreatedByUser)
                .WithMany(e => e.CreatedRequests)
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.AssigneeUser)
                .WithMany(e => e.AssignedRequests)
                .HasForeignKey(e => e.AssigneeUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Status)
                .HasDatabaseName("vacation_requests_status_idx");

            entity.HasIndex(e => e.SiteId)
                .HasDatabaseName("vacation_requests_site_id_idx");

            entity.HasIndex(e => e.CreatedAt)
                .IsDescending(true)
                .HasDatabaseName("vacation_requests_created_at_idx");

            entity.HasIndex(e => e.AssigneeUserId)
                .HasDatabaseName("vacation_requests_assignee_user_id_idx");
        });
    }
}
