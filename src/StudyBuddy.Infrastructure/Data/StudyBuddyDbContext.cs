using Microsoft.EntityFrameworkCore;
using StudyBuddy.Domain.Common;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Data.Configurations;

namespace StudyBuddy.Infrastructure.Data;

public sealed class StudyBuddyDbContext : DbContext
{
    public StudyBuddyDbContext(DbContextOptions<StudyBuddyDbContext> options) : base(options) { }

    public DbSet<Lecture> Lectures => Set<Lecture>();
    public DbSet<Summary> Summaries => Set<Summary>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new LectureConfiguration());
        modelBuilder.ApplyConfiguration(new SummaryConfiguration());
        modelBuilder.ApplyConfiguration(new QuizConfiguration());
        modelBuilder.ApplyConfiguration(new ChatMessageConfiguration());
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>().Where(e => e.State == EntityState.Modified))
            entry.Property(nameof(BaseEntity.UpdatedAt)).CurrentValue = DateTime.UtcNow;

        return base.SaveChangesAsync(cancellationToken);
    }
}
