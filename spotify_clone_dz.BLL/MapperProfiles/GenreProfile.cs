using AutoMapper;
using spotify_clone_dz.BLL.Dtos.Genre;
using spotify_clone_dz.DAL.Entities;

namespace spotify_clone_dz.BLL.MapperProfiles
{
    public class GenreProfile : Profile
    {
        public GenreProfile()
        {
            // CreateGenreDto -> GenreEntity
            CreateMap<CreateGenreDto, GenreEntity>()
                .ForMember(dest => dest.NormalizedName, opt => opt.MapFrom(src => src.Name.ToUpper()));

            // UpdateGenreDto -> GenreEntity
            CreateMap<UpdateGenreDto, GenreEntity>()
                .ForMember(dest => dest.NormalizedName, opt => opt.MapFrom(src => src.Name.ToUpper()));

            // GenreEntity -> GenreDto
            CreateMap<GenreEntity, GenreDto>();
        }
    }
}
