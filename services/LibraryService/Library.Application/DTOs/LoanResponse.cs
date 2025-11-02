namespace Library.Application.DTOs;

public record LoanResponse(Guid LoanId, Guid BookId, Guid UserId, DateTime BorrowedAt, DateTime? ReturnedAt);
