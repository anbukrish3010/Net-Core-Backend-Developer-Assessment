using AutoMapper;
using BookStore.DTOs;
using BookStore.Models;

namespace BookStore.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookDto>()
                .ForMember(dest => dest.MLACitation,
                opt => opt.MapFrom(src =>
                $"{src.AuthorLastName},{src.AuthorFirstName}.{src.Title}. {src.Publisher},{src.PublicationYear}."))
                .ForMember(dest => dest.ChicagoCitation,
                opt => opt.MapFrom(src =>
                $"{src.AuthorLastName}, {src.AuthorFirstName}. {src.Title}. {src.City}: {src.Publisher}, {src.PublicationYear}."));

            CreateMap<CreateBookDto, Book>();
        }
    }
}
