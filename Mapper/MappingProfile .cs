using AutoMapper;
using BlogWebAPI.DTO.POST;
using BlogWebAPI.DTO.USER;
using BlogWebAPI.Model;

namespace BlogWebAPI.Mapper
{
    public class MappingProfile :Profile
    {

        public MappingProfile() {

            CreateMap<Posts, PostRequestDto>().ReverseMap();
            CreateMap<LoginRequestDTO, User>();
            CreateMap<RegisterDTO, User>();
        }
    }
}
