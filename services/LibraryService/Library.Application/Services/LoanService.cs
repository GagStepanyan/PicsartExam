using AutoMapper;
using Library.Application.DTOs;
using Library.Application.Interfaces;
using Library.Domain.Common;
using Library.Domain.Entities;
using Library.Domain.Interfaces;

namespace Library.Application.Services;

public class LoanService
{
    private readonly IBookRepository _books;
    private readonly ILoanRepository _loans;
    private readonly IUsersClient _users;
    private readonly IMapper _mapper;

    public LoanService(IBookRepository books, ILoanRepository loans, IUsersClient users, IMapper mapper)
    {
        _books = books;
        _loans = loans;
        _users = users;
        _mapper = mapper;
    }

    /// <summary>
    /// Borrow a book: requires a valid JWT (user must exist) and available copies > 0.
    /// </summary>
    public async Task<Result<LoanResponse>> BorrowAsync(
        BorrowBookRequest request,
        string jwt,
        CancellationToken cancellationToken = default)
    {
        // Authenticate user by calling UsersService /me
        var currentUser = await _users.GetCurrentUserAsync(jwt, cancellationToken);
        if (currentUser is null)
            return Result<LoanResponse>.Failure("Authentication failed.");

        // Validate book
        var book = await _books.GetByIdAsync(request.BookId, cancellationToken);
        if (book is null)
            return Result<LoanResponse>.Failure("Book not found.");

        if (book.AvailableCopies <= 0)
            return Result<LoanResponse>.Failure("No available copies.");

        // Ensure there is no active loan for this user & book
        var existing = await _loans.GetActiveLoanAsync(currentUser.Id, request.BookId, cancellationToken);
        if (existing is not null)
            return Result<LoanResponse>.Failure("You already borrowed this book.");

        // Create loan
        var loan = new Loan
        {
            BookId = book.Id,
            UserId = currentUser.Id,
            BorrowedAt = DateTime.UtcNow,
            ReturnedAt = null
        };

        // Persist loan and update inventory
        await _loans.AddAsync(loan, cancellationToken);

        book.AvailableCopies -= 1;
        await _books.UpdateAsync(book, cancellationToken);

        return Result<LoanResponse>.Success(new LoanResponse(
            LoanId: loan.Id,
            BookId: loan.BookId,
            UserId: loan.UserId,
            BorrowedAt: loan.BorrowedAt,
            ReturnedAt: loan.ReturnedAt
        ));
    }

    /// <summary>
    /// Return a book: user must have an active loan for the specified book.
    /// </summary>
    public async Task<Result<LoanResponse>> ReturnAsync(
        ReturnBookRequest request,
        string jwt,
        CancellationToken cancellationToken = default)
    {
        // Authenticate user
        var currentUser = await _users.GetCurrentUserAsync(jwt, cancellationToken);
        if (currentUser is null)
            return Result<LoanResponse>.Failure("Authentication failed.");

        // Validate book
        var book = await _books.GetByIdAsync(request.BookId, cancellationToken);
        if (book is null)
            return Result<LoanResponse>.Failure("Book not found.");

        // Find active loan
        var loan = await _loans.GetActiveLoanAsync(currentUser.Id, request.BookId, cancellationToken);
        if (loan is null)
            return Result<LoanResponse>.Failure("No active loan to return.");

        // Close loan and restore inventory
        loan.ReturnedAt = DateTime.UtcNow;
        await _loans.UpdateAsync(loan, cancellationToken);

        book.AvailableCopies += 1;
        await _books.UpdateAsync(book, cancellationToken);

        return Result<LoanResponse>.Success(new LoanResponse(
            LoanId: loan.Id,
            BookId: loan.BookId,
            UserId: loan.UserId,
            BorrowedAt: loan.BorrowedAt,
            ReturnedAt: loan.ReturnedAt
        ));
    }

    /// <summary>
    /// List loans for the current user.
    /// </summary>
    public async Task<Result<IEnumerable<LoanResponse>>> GetMyLoansAsync(
        string jwt,
        CancellationToken cancellationToken = default)
    {
        var currentUser = await _users.GetCurrentUserAsync(jwt, cancellationToken);
        if (currentUser is null)
            return Result<IEnumerable<LoanResponse>>.Failure("Authentication failed.");

        var loans = await _loans.GetByUserAsync(currentUser.Id, cancellationToken);

        var result = loans.Select(l => new LoanResponse(
            LoanId: l.Id,
            BookId: l.BookId,
            UserId: l.UserId,
            BorrowedAt: l.BorrowedAt,
            ReturnedAt: l.ReturnedAt));

        return Result<IEnumerable<LoanResponse>>.Success(result);
    }
}
