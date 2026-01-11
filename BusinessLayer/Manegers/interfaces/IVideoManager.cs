using BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Manegers.interfaces
{
    public interface IVideoManager
    {
        IEnumerable<Video?> getAll();
        Task<Video?> GetVideoById(int id);
        Task<IEnumerable<Video?>> GetVideoByTitle(string title);
        Task uploadVideo(Video video);
    }
}
