using BasicDBManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace BasicDBManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UnitOfWorkController : ControllerBase
    {
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public UnitOfWorkController(IUnitOfWorkManager unitOfWorkManager)
        {
            _unitOfWorkManager = unitOfWorkManager;
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveChanges()
        {
            try
            {
                var result = await _unitOfWorkManager.SaveAllChangesAsync();
                return Ok(new { success = result, message = result ? "All changes saved successfully" : "No changes to save" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpPost("discard")]
        public async Task<IActionResult> DiscardChanges()
        {
            try
            {
                var result = await _unitOfWorkManager.DiscardAllChangesAsync();
                return Ok(new { success = result, message = result ? "All changes discarded successfully" : "No changes to discard" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(new { hasUnsavedChanges = _unitOfWorkManager.HasUnsavedChanges });
        }
    }
}
