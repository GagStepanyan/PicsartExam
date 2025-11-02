namespace Library.Core.DTOs;

public record LoanCreateDto(Guid BookId);
public record LoanReadDto(Guid Id, Guid BookId, Guid UserId, DateTime BorrowedAt, DateTime? ReturnedAt);
