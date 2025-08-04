using GenericRepo.Interface;
using GenericRepo.Models;
using Microsoft.AspNetCore.Mvc;

namespace GenericRepo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IgenericRepo<Admin> _igenericRepo;
        public AdminController(IgenericRepo<Admin> igenericRepo)
        {
            _igenericRepo = igenericRepo;
        }
        [HttpPost]
        public Task<Admin> add(Admin obj)
        {
            var user = _igenericRepo.add(obj);
            if (user != null)
            {
                return user;
            }
            throw new MissingFieldException();
        }

        [HttpGet]
        public Task<List<Admin>> GetAll()
        {
            var user = _igenericRepo.GetAll();
            if (user != null)
            {
                return user;
            }
            throw new MissingFieldException();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _igenericRepo.GetById(id);
            if (user != null)
            {
                return Ok(user);
            }

            return NotFound(new { message = $"No user with Id: {id}" });
        }


        [HttpPut("{id}")]
        public async Task<Admin> Update(Admin obj, int id)
        {
            var user = await _igenericRepo.Update(obj, id);
            if (user != null)
            {
                return user;
            }
            throw new FileNotFoundException();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _igenericRepo.Delete(id);
            if (result)
            {
                return Ok($"User with ID {id} deleted.");
            }
            return NotFound($"User with ID {id} not found.");
        }

    }

}
