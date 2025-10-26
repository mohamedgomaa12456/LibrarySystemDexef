using AutoMapper;
using LibrarySystem.DTOs.BookDtos;
using LibrarySystemDexef.Models;

namespace LibrarySystemDexef.Profiles
{
    /// <summary>
    /// Defines mappings between Book entities and their DTOs.
    /// </summary>
    public class BookProfile : Profile
    {
        public BookProfile()
        {
            // Entity -> View DTO
            CreateMap<Book, BookViewDto>();

            // Create DTO -> Entity
            CreateMap<BookCreateDto, Book>()
                .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => true));

            // Update DTO -> Entity
            CreateMap<BookUpdateDto, Book>();
        }
    }
}
