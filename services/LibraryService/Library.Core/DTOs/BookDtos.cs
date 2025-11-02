namespace Library.Core.DTOs;

public record BookCreateDto(string Isbn, string Title, string Author, int TotalCopies);
public record BookReadDto(Guid Id, string Isbn, string Title, string Author, int TotalCopies, int AvailableCopies);
public record BookUpdateDto(string Title, string Author, int TotalCopies);
