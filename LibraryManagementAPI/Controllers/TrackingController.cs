using LibraryManagementAPI.Interface;
using LibraryManagementAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrackingController : ControllerBase
    {
        private readonly ITracking _repo;

        public TrackingController(ITracking repo)
        {
            _repo = repo;
        }

        
        [HttpPost("CreateTracking")]
        public IActionResult Create(TrackingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(new { Message = _repo.CreateTracking(model) });
        }

        
        [HttpPut("UpdateTracking")]
        public IActionResult Update(TrackingModel model)
        {

            return Ok(new { Message = _repo.UpdateTracking(model) });
        }

        
        [HttpDelete("DeleteTracking")]
        public IActionResult Delete(int id)
        {
            return Ok(new { Message = _repo.DeleteTracking(id) });
        }

        
        [HttpGet("GetAllTracking")]
        public IActionResult GetAll()
        {
            return Ok(_repo.GetAllTracking());
        }

        
        [HttpGet("GetTrackingById/{id}")]
        public IActionResult GetById(int id)
        {
            var result = _repo.GetTrackingById(id);

            if (result == null)
                return NotFound(new { Message = "Tracking record not found" });

            return Ok(result);
        }

    }
}
