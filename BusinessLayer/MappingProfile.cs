using AutoMapper;
using BusinessLayer.Models;
using DataAccessLayer.entities;
using DataLayer.entities;
using Microsoft.AspNetCore.Identity;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Person, PersonEntity>().ReverseMap();
        CreateMap<User, IdentityUser>().ReverseMap();
        CreateMap<Video, VideoEntity>()
        .ForMember(dest => dest.Id, opt => opt.Ignore())         
        .ForMember(dest => dest.VideoFile, opt => opt.Ignore())  
        .ReverseMap()
        .ForMember(dest => dest.VideoFile, opt => opt.Ignore());
    }
}
