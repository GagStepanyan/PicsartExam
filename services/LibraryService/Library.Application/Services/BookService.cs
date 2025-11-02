using Library.Domain.Common;
using Library.Domain.Entities;
using Library.Domain.Interfaces;
using AutoMapper;
using Library.Application.DTOs;
using Library.Application.Interfaces;

namespace Library.Application.Services;

public class BookService
{
    private readonly IBookRepository _books;
    private readonly IUsersClient _users;
    private readonly IMapper _mapper;

    public BookService(IBookRepository books, IUsersClient users, IMapper mapper)
    {
        _books = books;
        _users = users;
        _mapper = mapper;
    }

    public async Task<Result<string>> AddBookAsync(AddBookRequest request, string jwt, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetCurrentUserAsync(jwt, cancellationToken);

        if (user is null || user.Role != "Admin")
            return Result<string>.Failure("Only Admins can add books.");

        var book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            TotalCopies = request.TotalCopies,
            AvailableCopies = request.TotalCopies
        };

        await _books.AddAsync(book, cancellationToken);

        return Result<string>.Success("Book added successfully.");
    }

    public async Task<Result<IEnumerable<BookResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var books = await _books.GetAllAsync(cancellationToken);

        var response = _mapper.Map<IEnumerable<BookResponse>>(books);
        return Result<IEnumerable<BookResponse>>.Success(response);
    }

}
