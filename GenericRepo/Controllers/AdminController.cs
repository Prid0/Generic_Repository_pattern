using GenericRepo.Models;
using GenericRepo.Services;
using Microsoft.AspNetCore.Mvc;

namespace GenericRepo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AdminService _adminService;
        public AdminController(AdminService adminService)
        {
            _adminService = adminService;
        }
        [HttpPost]
        public Task<Admin> add(Admin obj)
        {
            var user = _adminService.AddAdmin(obj);
            if (user != null)
            {
                return user;
            }
            throw new MissingFieldException();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAdmin()
        {
            var user = await _adminService.GetallAdmin();
            if (user != null)
            {
                return Ok(user);
            }
            return NotFound();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _adminService.GetById(id);
            if (user != null)
            {
                return Ok(user);
            }

            return NotFound(new { message = $"No user with Id: {id}" });
        }


        [HttpPut("{id}")]
        public async Task<bool> Update(Admin obj, int id)
        {
            var user = await _adminService.Update(obj, id);
            if (!user)
            {
                return false;
            }
            return true;
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _adminService.Delete(id);
            if (result)
            {
                return Ok($"User with ID {id} deleted.");
            }
            return NotFound($"User with ID {id} not found.");
        }

    }

}
