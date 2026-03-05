using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Common;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Data;

namespace StudyBuddy.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly StudyBuddyDbContext Db;
    protected readonly DbSet<T> Set;

    protected Repository(StudyBuddyDbContext db) { Db = db; Set = db.Set<T>(); }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await Set.FindAsync(new object[] { id }, ct);

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().ToListAsync(ct);

    public virtual async Task AddAsync(T entity, CancellationToken ct = default) =>
        await Set.AddAsync(entity, ct);

    public virtual Task UpdateAsync(T entity, CancellationToken ct = default) { Set.Update(entity); return Task.CompletedTask; }

    public virtual Task DeleteAsync(T entity, CancellationToken ct = default) { Set.Remove(entity); return Task.CompletedTask; }

    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        await Set.AnyAsync(e => e.Id == id, ct);
}

public sealed class LectureRepository : Repository<Lecture>, ILectureRepository
{
    public LectureRepository(StudyBuddyDbContext db) : base(db) { }

    public async Task<IEnumerable<Lecture>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default) =>
        await Db.Lectures.AsNoTracking()
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

    public async Task<int> GetTotalCountAsync(CancellationToken ct = default) =>
        await Db.Lectures.CountAsync(ct);
}

public sealed class SummaryRepository : Repository<Summary>, ISummaryRepository
{
    public SummaryRepository(StudyBuddyDbContext db) : base(db) { }

    public async Task<IEnumerable<Summary>> GetByLectureIdAsync(Guid lectureId, CancellationToken ct = default) =>
        await Db.Summaries.AsNoTracking()
            .Where(s => s.LectureId == lectureId)
            .OrderByDescending(s => s.CreatedAt).ToListAsync(ct);

    public async Task<Summary?> GetLatestByLectureIdAsync(Guid lectureId, CancellationToken ct = default) =>
        await Db.Summaries.AsNoTracking()
            .Where(s => s.LectureId == lectureId)
            .OrderByDescending(s => s.CreatedAt).FirstOrDefaultAsync(ct);
}

public sealed class QuizRepository : Repository<Quiz>, IQuizRepository
{
    public QuizRepository(StudyBuddyDbContext db) : base(db) { }

    public async Task<IEnumerable<Quiz>> GetByLectureIdAsync(Guid lectureId, CancellationToken ct = default) =>
        await Db.Quizzes.AsNoTracking()
            .Where(q => q.LectureId == lectureId)
            .OrderByDescending(q => q.CreatedAt).ToListAsync(ct);

    public async Task<Quiz?> GetLatestByLectureIdAsync(Guid lectureId, CancellationToken ct = default) =>
        await Db.Quizzes.AsNoTracking()
            .Where(q => q.LectureId == lectureId)
            .OrderByDescending(q => q.CreatedAt).FirstOrDefaultAsync(ct);
}

public sealed class ChatMessageRepository : Repository<ChatMessage>, IChatMessageRepository
{
    public ChatMessageRepository(StudyBuddyDbContext db) : base(db) { }

    public async Task<IEnumerable<ChatMessage>> GetByLectureIdAsync(Guid lectureId, CancellationToken ct = default) =>
        await Db.ChatMessages.AsNoTracking()
            .Where(c => c.LectureId == lectureId)
            .OrderBy(c => c.CreatedAt).ToListAsync(ct);

    public async Task<IEnumerable<ChatMessage>> GetBySessionIdAsync(Guid sessionId, CancellationToken ct = default) =>
        await Db.ChatMessages.AsNoTracking()
            .Where(c => c.SessionId == sessionId)
            .OrderBy(c => c.CreatedAt).ToListAsync(ct);

    public async Task<IEnumerable<ChatMessage>> GetSessionHistoryAsync(
        Guid lectureId, Guid sessionId, int limit = 10, CancellationToken ct = default) =>
        await Db.ChatMessages.AsNoTracking()
            .Where(c => c.LectureId == lectureId && c.SessionId == sessionId)
            .OrderByDescending(c => c.CreatedAt).Take(limit)
            .OrderBy(c => c.CreatedAt).ToListAsync(ct);
}
