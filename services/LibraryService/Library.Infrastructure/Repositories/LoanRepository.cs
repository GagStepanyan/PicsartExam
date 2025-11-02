using Microsoft.EntityFrameworkCore;
using Library.Domain.Entities;
using Library.Domain.Interfaces;

namespace Library.Infrastructure.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _db;

    public LoanRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        await _db.Loans.AddAsync(loan, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Loan>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _db.Loans.Where(l => l.UserId == userId).ToListAsync(cancellationToken);

    public Task<Loan?> GetActiveLoanAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default)
        => _db.Loans.FirstOrDefaultAsync(l => l.UserId == userId && l.BookId == bookId && l.ReturnedAt == null, cancellationToken);

    public async Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        _db.Loans.Update(loan);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
