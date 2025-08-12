using GenericRepo.Models;
using GenericRepo.Services;
using Microsoft.AspNetCore.Mvc;

namespace GenericRepo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        public UserController(UserService userService)
        {
            _userService = userService;
        }


        [HttpPost]
        public async Task<users> add(users obj)
        {
            var user = await _userService.Adduser(obj);
            if (user != null)
            {
                return user;
            }
            throw new MissingFieldException();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var user = await _userService.GetallUser();
            if (user != null)
            {
                return Ok(user);
            }
            return NotFound();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetById(id);
            if (user != null)
            {
                return Ok(user);
            }

            return NotFound(new { message = $"No user with Id: {id}" });
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(users obj, int id)
        {
            var user = await _userService.Update(obj, id);
            if (user != null)
            {
                return Ok(user);
            }
            return NotFound();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.Delete(id);
            if (result)
            {
                return Ok($"User with ID {id} deleted.");
            }
            return NotFound($"User with ID {id} not found.");
        }

    }
}
