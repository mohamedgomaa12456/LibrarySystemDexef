using AutoMapper;
using LibrarySystem.DTOs.BorrowDtos;
using LibrarySystem.Entities;

namespace LibrarySystemDexef.Profiles
{
    /// <summary>
    /// Defines mappings for borrow and return book operations.
    /// </summary>
    public class BorrowProfile : Profile
    {
        public BorrowProfile()
        {
            // Entity -> View DTO
            CreateMap<BorrowedBook, BorrowedBookViewDto>()
                .ForMember(dest => dest.BookTitle,
                           opt => opt.MapFrom(src => src.Book.Title));

            // Request DTO -> Entity
            CreateMap<BorrowRequestDto, BorrowedBook>()
                .ForMember(dest => dest.BorrowedDate,
                           opt => opt.MapFrom(src => DateTime.UtcNow));
        }
    }
}
