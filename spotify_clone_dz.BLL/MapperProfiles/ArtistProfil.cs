using AutoMapper;
using spotify_clone_dz.BLL.Dtos.Artist;
using spotify_clone_dz.DAL.Entities;

namespace spotify_clone_dz.BLL.MapperProfiles
{
    public class ArtistProfil : Profile
    {
        public ArtistProfil() 
        { 
            CreateMap<CreateArtistDto, ArtistEntity>();
        }
    }
}
