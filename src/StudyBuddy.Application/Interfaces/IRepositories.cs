using StudyBuddy.Domain.Common;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(T entity, CancellationToken ct = default);
    Task DeleteAsync(T entity, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
}

public interface ILectureRepository : IRepository<Lecture>
{
    Task<IEnumerable<Lecture>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
    Task<int> GetTotalCountAsync(CancellationToken ct = default);
}

public interface ISummaryRepository : IRepository<Summary>
{
    Task<IEnumerable<Summary>> GetByLectureIdAsync(Guid lectureId, CancellationToken ct = default);
    Task<Summary?> GetLatestByLectureIdAsync(Guid lectureId, CancellationToken ct = default);
}

public interface IQuizRepository : IRepository<Quiz>
{
    Task<IEnumerable<Quiz>> GetByLectureIdAsync(Guid lectureId, CancellationToken ct = default);
    Task<Quiz?> GetLatestByLectureIdAsync(Guid lectureId, CancellationToken ct = default);
}

public interface IChatMessageRepository : IRepository<ChatMessage>
{
    Task<IEnumerable<ChatMessage>> GetByLectureIdAsync(Guid lectureId, CancellationToken ct = default);
    Task<IEnumerable<ChatMessage>> GetBySessionIdAsync(Guid sessionId, CancellationToken ct = default);
    Task<IEnumerable<ChatMessage>> GetSessionHistoryAsync(
        Guid lectureId, Guid sessionId, int limit = 10, CancellationToken ct = default);
}

public interface IUnitOfWork : IAsyncDisposable
{
    ILectureRepository Lectures { get; }
    ISummaryRepository Summaries { get; }
    IQuizRepository Quizzes { get; }
    IChatMessageRepository ChatMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
