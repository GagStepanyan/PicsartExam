using AutoMapper;
using Library.Domain.Entities;
using Library.Application.DTOs;

namespace Library.Application.Mapping;

public class BookMappingProfile : Profile
{
    public BookMappingProfile()
    {
        CreateMap<Book, BookResponse>();
    }
}
