using BusinessLayer.Manegers.interfaces;
using BusinessLayer.Models;
using Microsoft.AspNetCore.Mvc;
namespace Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class VideoController : ControllerBase
{
    private readonly IVideoManager _videoManager;
    public VideoController(IVideoManager vidmanager)
    {
        _videoManager = vidmanager;
    }

    [HttpGet("all")]
    public async Task<IActionResult> getAllVids()
    {
        if(!ModelState.IsValid){
            return BadRequest(ModelState);
        }
        var videos = _videoManager.getAll();
        if (videos == null) {
            return NotFound(new { message = "no videos" });
        }
        return Ok(videos);
    }

    [HttpPost("newVideo")]
    public async Task<IActionResult> addVideo([FromForm]Video video) {
        if (video == null) {
            return BadRequest();
        }
        await _videoManager.uploadVideo(video);
        return Ok(new {message = "video uploaded successfully"});
    
    }
}