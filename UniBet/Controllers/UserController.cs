using Microsoft.AspNetCore.Mvc;
using UniBet.Entities;
using UniBet.DTOs; 
using UniBet.Interfaces.IServices;

namespace UniBet.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        public UserController(IUserService service)
        {
             _service =  service;
        }

        [HttpGet]
        
        public IActionResult GetUserData([FromQuery]int Id)
        {
            
            User userResponse = _service.GetUserData(Id);
            return Ok(userResponse);
        }

        [HttpPost]

        public IActionResult Deposit ([FromBody]DepositDTO desposit)
        {
            try
            {
                
                _service.Deposit(desposit);
                return Created();

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }
    }
}
