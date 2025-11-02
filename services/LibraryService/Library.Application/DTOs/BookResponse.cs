namespace Library.Application.DTOs;

public record BookResponse(Guid Id, string Title, string Author, int AvailableCopies);
