using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Infrastructure.Data.Configurations;

public sealed class LectureConfiguration : IEntityTypeConfiguration<Lecture>
{
    public void Configure(EntityTypeBuilder<Lecture> b)
    {
        b.ToTable("Lectures");
        b.HasKey(l => l.Id);
        b.Property(l => l.Id).ValueGeneratedNever();
        b.Property(l => l.Title).IsRequired().HasMaxLength(500);
        b.Property(l => l.Content).IsRequired().HasColumnType("text");
        b.Property(l => l.Description).HasMaxLength(1000);
        b.Property(l => l.ContentLength).IsRequired();
        b.Property(l => l.CreatedAt).IsRequired().HasColumnType("timestamp with time zone");
        b.Property(l => l.UpdatedAt).HasColumnType("timestamp with time zone");

        b.HasMany(l => l.Summaries).WithOne(s => s.Lecture)
            .HasForeignKey(s => s.LectureId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(l => l.Quizzes).WithOne(q => q.Lecture)
            .HasForeignKey(q => q.LectureId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(l => l.ChatMessages).WithOne(c => c.Lecture)
            .HasForeignKey(c => c.LectureId).OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(l => l.CreatedAt).HasDatabaseName("IX_Lectures_CreatedAt");
    }
}

public sealed class SummaryConfiguration : IEntityTypeConfiguration<Summary>
{
    public void Configure(EntityTypeBuilder<Summary> b)
    {
        b.ToTable("Summaries");
        b.HasKey(s => s.Id);
        b.Property(s => s.Id).ValueGeneratedNever();
        b.Property(s => s.Content).IsRequired().HasColumnType("text");
        b.Property(s => s.TokensUsed).IsRequired();
        b.Property(s => s.ModelUsed).IsRequired().HasMaxLength(100);
        b.Property(s => s.CreatedAt).IsRequired().HasColumnType("timestamp with time zone");
        b.Property(s => s.UpdatedAt).HasColumnType("timestamp with time zone");
        b.HasIndex(s => s.LectureId).HasDatabaseName("IX_Summaries_LectureId");
        b.HasIndex(s => new { s.LectureId, s.CreatedAt }).HasDatabaseName("IX_Summaries_LectureId_CreatedAt");
    }
}

public sealed class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> b)
    {
        b.ToTable("Quizzes");
        b.HasKey(q => q.Id);
        b.Property(q => q.Id).ValueGeneratedNever();
        b.Property(q => q.QuestionsJson).IsRequired().HasColumnType("text");
        b.Property(q => q.QuestionCount).IsRequired();
        b.Property(q => q.TokensUsed).IsRequired();
        b.Property(q => q.ModelUsed).IsRequired().HasMaxLength(100);
        b.Property(q => q.CreatedAt).IsRequired().HasColumnType("timestamp with time zone");
        b.Property(q => q.UpdatedAt).HasColumnType("timestamp with time zone");
        b.HasIndex(q => q.LectureId).HasDatabaseName("IX_Quizzes_LectureId");
    }
}

public sealed class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> b)
    {
        b.ToTable("ChatMessages");
        b.HasKey(c => c.Id);
        b.Property(c => c.Id).ValueGeneratedNever();
        b.Property(c => c.Content).IsRequired().HasColumnType("text");
        b.Property(c => c.Role).IsRequired().HasConversion<string>().HasMaxLength(20);
        b.Property(c => c.ModelUsed).HasMaxLength(100);
        b.Property(c => c.CreatedAt).IsRequired().HasColumnType("timestamp with time zone");
        b.Property(c => c.UpdatedAt).HasColumnType("timestamp with time zone");
        b.HasIndex(c => c.LectureId).HasDatabaseName("IX_ChatMessages_LectureId");
        b.HasIndex(c => c.SessionId).HasDatabaseName("IX_ChatMessages_SessionId");
        b.HasIndex(c => new { c.LectureId, c.SessionId, c.CreatedAt })
            .HasDatabaseName("IX_ChatMessages_LectureId_SessionId_CreatedAt");
    }
}
