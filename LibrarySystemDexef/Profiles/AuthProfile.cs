using AutoMapper;
using LibrarySystem.DTOs.AuthDtos;
using LibrarySystemDexef.Models;

namespace LibrarySystemDexef.Profiles
{
    /// <summary>
    /// Defines mappings between ApplicationUser and UserDto for authentication operations.
    /// </summary>
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<ApplicationUser, UserDto>();
        }
    }
}
