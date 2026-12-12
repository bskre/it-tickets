using ItTickets.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ItTickets.Api.Data;

public sealed class TicketsDbContext(DbContextOptions<TicketsDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<UserCategory> UserCategories => Set<UserCategory>();
    public DbSet<SlaRule> SlaRules => Set<SlaRule>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();
    public DbSet<TicketHistoryEntry> TicketHistory => Set<TicketHistoryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", table => table.HasCheckConstraint(
                "CK_users_role",
                "role IN ('Заявитель', 'Исполнитель', 'Руководитель', 'Администратор')"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.FullName).HasColumnName("name").IsRequired();
            entity.Property(x => x.Role).HasColumnName("role").IsRequired();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name").IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.DefaultAssigneeId).HasColumnName("default_assignee_id");
            entity.HasOne(x => x.DefaultAssignee)
                .WithMany(x => x.DefaultCategories)
                .HasForeignKey(x => x.DefaultAssigneeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<UserCategory>(entity =>
        {
            entity.ToTable("user_categories");
            entity.HasKey(x => new { x.UserId, x.CategoryId });
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.CategoryId).HasColumnName("category_id");
            entity.HasOne(x => x.User)
                .WithMany(x => x.Categories)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Category)
                .WithMany(x => x.Executors)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SlaRule>(entity =>
        {
            entity.ToTable("sla_rules", table =>
            {
                table.HasCheckConstraint(
                    "CK_sla_rules_priority",
                    "priority IN ('Критический', 'Высокий', 'Средний', 'Низкий')");
                table.HasCheckConstraint("CK_sla_rules_response_ms", "response_ms >= 0");
                table.HasCheckConstraint("CK_sla_rules_resolution_ms", "resolution_ms >= 0");
                table.HasCheckConstraint("CK_sla_rules_mode", "mode IN ('8x5', '24x7')");
            });
            entity.HasKey(x => x.Priority);
            entity.Property(x => x.Priority).HasColumnName("priority");
            entity.Property(x => x.ResponseMs).HasColumnName("response_ms");
            entity.Property(x => x.ResolutionMs).HasColumnName("resolution_ms");
            entity.Property(x => x.Mode).HasColumnName("mode");
            entity.HasData(
                new SlaRule { Priority = "Критический", ResponseMs = 3_600_000, ResolutionMs = 14_400_000, Mode = "24x7" },
                new SlaRule { Priority = "Высокий", ResponseMs = 7_200_000, ResolutionMs = 28_800_000, Mode = "24x7" },
                new SlaRule { Priority = "Средний", ResponseMs = 14_400_000, ResolutionMs = 57_600_000, Mode = "8x5" },
                new SlaRule { Priority = "Низкий", ResponseMs = 28_800_000, ResolutionMs = 144_000_000, Mode = "8x5" });
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("tickets", table =>
            {
                table.HasCheckConstraint(
                    "CK_tickets_type",
                    "type IN ('Инцидент', 'Запрос на обслуживание')");
                table.HasCheckConstraint(
                    "CK_tickets_status",
                    "status IN ('Новая', 'В работе', 'Ожидание', 'Решена', 'Закрыта')");
                table.HasCheckConstraint("CK_tickets_paused_total", "paused_total >= 0");
            });
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Type).HasColumnName("type");
            entity.Property(x => x.Subject).HasColumnName("subject");
            entity.Property(x => x.Description).HasColumnName("description");
            entity.Property(x => x.Priority).HasColumnName("priority");
            entity.Property(x => x.CategoryId).HasColumnName("category_id");
            entity.Property(x => x.AuthorId).HasColumnName("author_id");
            entity.Property(x => x.AssigneeId).HasColumnName("assignee_id");
            entity.Property(x => x.Status).HasColumnName("status");
            entity.Property(x => x.Created).HasColumnName("created");
            entity.Property(x => x.FirstAt).HasColumnName("first_at");
            entity.Property(x => x.ResolvedAt).HasColumnName("resolved_at");
            entity.Property(x => x.PausedAt).HasColumnName("paused_at");
            entity.Property(x => x.PausedTotal).HasColumnName("paused_total").HasDefaultValue(0L);
            entity.HasIndex(x => new { x.AuthorId, x.Created });
            entity.HasIndex(x => new { x.AssigneeId, x.Status });
            entity.HasIndex(x => new { x.CategoryId, x.Status });
            entity.HasOne(x => x.SlaRule)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.Priority)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Category)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Author)
                .WithMany(x => x.AuthoredTickets)
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Assignee)
                .WithMany(x => x.AssignedTickets)
                .HasForeignKey(x => x.AssigneeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<TicketComment>(entity =>
        {
            entity.ToTable("ticket_comments");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.TicketId).HasColumnName("ticket_id");
            entity.Property(x => x.AuthorId).HasColumnName("author_id");
            entity.Property(x => x.Text).HasColumnName("text");
            entity.Property(x => x.Created).HasColumnName("created");
            entity.HasIndex(x => new { x.TicketId, x.Created });
            entity.HasOne(x => x.Ticket)
                .WithMany(x => x.Comments)
                .HasForeignKey(x => x.TicketId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Author)
                .WithMany(x => x.Comments)
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TicketHistoryEntry>(entity =>
        {
            entity.ToTable("ticket_history");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.TicketId).HasColumnName("ticket_id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.Action).HasColumnName("action");
            entity.Property(x => x.Created).HasColumnName("created");
            entity.HasIndex(x => new { x.TicketId, x.Created });
            entity.HasOne(x => x.Ticket)
                .WithMany(x => x.History)
                .HasForeignKey(x => x.TicketId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.User)
                .WithMany(x => x.HistoryEntries)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        SeedReferenceData(modelBuilder);
    }

    private static void SeedReferenceData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User { Id = "u1", FullName = "Анна Орлова", Role = "Заявитель" },
            new User { Id = "u2", FullName = "Игорь Власов", Role = "Исполнитель" },
            new User { Id = "u3", FullName = "Мария Седова", Role = "Исполнитель" },
            new User { Id = "u4", FullName = "Павел Громов", Role = "Руководитель" },
            new User { Id = "u5", FullName = "Администратор", Role = "Администратор" });

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Сеть и VPN", DefaultAssigneeId = "u2" },
            new Category { Id = 2, Name = "Оборудование", DefaultAssigneeId = "u2" },
            new Category { Id = 3, Name = "Программы", DefaultAssigneeId = "u3" },
            new Category { Id = 4, Name = "Доступы и учётки", DefaultAssigneeId = "u3" });

        modelBuilder.Entity<UserCategory>().HasData(
            new UserCategory { UserId = "u2", CategoryId = 1 },
            new UserCategory { UserId = "u2", CategoryId = 2 },
            new UserCategory { UserId = "u3", CategoryId = 3 },
            new UserCategory { UserId = "u3", CategoryId = 4 });
    }
}
