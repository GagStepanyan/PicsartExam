using Library.Domain.Entities;

namespace Library.Domain.Interfaces;

public interface ILoanRepository
{
    Task AddAsync(Loan loan, CancellationToken cancellationToken = default);
    Task<IEnumerable<Loan>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Loan?> GetActiveLoanAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default);
}
