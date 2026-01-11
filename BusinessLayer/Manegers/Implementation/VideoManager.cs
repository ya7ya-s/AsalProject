using BusinessLayer.Manegers.interfaces;
using BusinessLayer.Models;
using DataLayer.Repositories;
using AutoMapper;
using DataAccessLayer.entities;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace BusinessLayer.Manegers.Implementation
{
    public class VideoManager : IVideoManager
    {
        private readonly IRepository<VideoEntity> _repositories;
        private readonly IMapper _mapper;
        public VideoManager(IRepository<VideoEntity> repository, IMapper mapper)
        {
            _repositories = repository;
            _mapper = mapper;            
        }
        public IEnumerable<Video?> getAll()
        {
            var vids = _repositories.GetAll().ToList();
            return _mapper.Map<IEnumerable<Video>>(vids);    
        }
        public async Task<Video?> GetVideoById(int id)
        {
           var vid = _repositories.GetAll().FirstOrDefault(vid => vid.Id == id);
            return _mapper.Map<Video>(vid);
        }
        public async Task<IEnumerable<Video?>> GetVideoByTitle(string title)
        {
            var vids = _repositories.GetAll().Where(x => x.Title.Contains(title)).ToList();
            return _mapper.Map<IEnumerable<Video>>(vids);
        }

        public async Task uploadVideo(Video video)
        {
            using var stream = new MemoryStream();
            await video.VideoFile.CopyToAsync(stream);
            var vid = _mapper.Map<VideoEntity>(video);
            vid.VideoFile = stream.ToArray();
            _repositories.Create(vid);
        }
    }
}
