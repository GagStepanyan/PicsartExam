using Users.Domain.Entities;
using Users.Application.DTOs;
using AutoMapper;

namespace Users.Application.Mapping;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
               CreateMap<User, MeResponse>();

    }
}