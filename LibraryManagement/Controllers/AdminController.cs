using LibraryManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUserManagementService _userManagementService;

        public AdminController(IUserManagementService userManagementService)
        {
            _userManagementService = userManagementService;
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("role/{id}")]
        public async Task<IActionResult> UpdateRole(string id)
        {
            Guid Id = Guid.Parse(id);
            await _userManagementService.UpdateRole(Id);
            return NoContent();
        }
    }
}
