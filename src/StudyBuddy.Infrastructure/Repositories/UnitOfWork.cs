using Microsoft.EntityFrameworkCore.Storage;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Infrastructure.Data;

namespace StudyBuddy.Infrastructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly StudyBuddyDbContext _db;
    private IDbContextTransaction? _tx;

    public ILectureRepository Lectures { get; }
    public ISummaryRepository Summaries { get; }
    public IQuizRepository Quizzes { get; }
    public IChatMessageRepository ChatMessages { get; }

    public UnitOfWork(StudyBuddyDbContext db,
        ILectureRepository lectures, ISummaryRepository summaries,
        IQuizRepository quizzes, IChatMessageRepository chatMessages)
    {
        _db = db;
        Lectures = lectures;
        Summaries = summaries;
        Quizzes = quizzes;
        ChatMessages = chatMessages;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default) =>
        _tx = await _db.Database.BeginTransactionAsync(ct);

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_tx is not null) { await _tx.CommitAsync(ct); await _tx.DisposeAsync(); _tx = null; }
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_tx is not null) { await _tx.RollbackAsync(ct); await _tx.DisposeAsync(); _tx = null; }
    }

    public async ValueTask DisposeAsync()
    {
        if (_tx is not null) await _tx.DisposeAsync();
        await _db.DisposeAsync();
    }
}
