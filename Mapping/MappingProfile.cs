using AutoMapper;
using GovAuto.DTOs;
using GovAuto.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GovAuto.Mapping
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {

            CreateMap<User, UpdateUserRequest>().ReverseMap();

            CreateMap<UpdateUserRequest, UserProfile>().ReverseMap();



        }
    }
}
