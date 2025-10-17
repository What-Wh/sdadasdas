using AutoMapper;
using spotify_clone_dz.BLL.Dtos.Track;
using spotify_clone_dz.DAL.Entities;

namespace spotify_clone_dz.BLL.MapperProfiles
{
    public class TrackProfile : Profile
    {
        public TrackProfile()
        {
            // CreateTrackDto -> TrackEntity
            CreateMap<CreateTrackDto, TrackEntity>()
                .ForMember(dest => dest.AudioUrl, opt => opt.MapFrom(src => string.Empty))
                .ForMember(dest => dest.GenreId, opt => opt.Ignore());

            CreateMap<TrackEntity, TrackDto>();
        }
    }
}
