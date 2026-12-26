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

    public DbSet<RoleEntity> Roles => Set<RoleEntity>();
    public DbSet<StatusEntity> Statuses => Set<StatusEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RoleEntity>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
            entity.HasAlternateKey(e => e.Code).HasName("roles_code_key");
        });

        modelBuilder.Entity<StatusEntity>(entity =>
        {
            entity.ToTable("statuses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
            entity.HasAlternateKey(e => e.Code).HasName("statuses_code_key");
        });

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
            entity.ToTable("users");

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
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Ignore(e => e.Role);
            entity.HasOne(e => e.RoleRef)
                .WithMany()
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_role_id_fkey");
            entity.Navigation(e => e.RoleRef).AutoInclude();
            entity.HasIndex(e => e.RoleId)
                .HasDatabaseName("users_role_id_idx");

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
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Ignore(e => e.Status);
            entity.HasOne(e => e.StatusRef)
                .WithMany()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("vacation_requests_status_id_fkey");
            entity.Navigation(e => e.StatusRef).AutoInclude();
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

            entity.HasIndex(e => e.StatusId)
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
