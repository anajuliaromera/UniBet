using Microsoft.AspNetCore.Mvc;
using UniBet.DTOs;
using UniBet.Interfaces.IServices;

namespace UniBet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private readonly IGameService _service;
        public GameController(IGameService service)
        {
            _service =  service;
        }


        [HttpPost("Create")]

        public IActionResult CreateGame(GameDTO creategame)
        {
            _service.CreateGame(creategame);
            return Ok("Game created successfully");
        }

        [HttpGet("FindOne")]
        public IActionResult GetGameData([FromQuery] int Id)
        {
            var gameResponse = _service.GetGameData(Id);
            return Ok(gameResponse);
        }

        [HttpGet("FindAll")]
        public IActionResult GetAllGames()
        {
            var gamesResponse = _service.GetAllGames();
            return Ok(gamesResponse);
        }

        [HttpPut("Edit")]
        public IActionResult EditGame([FromQuery] int Id, [FromBody] GameDTO editGame)
        {
            try
            {
                _service.EditGame(Id, editGame);
                return Ok("Game edited successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("DeleteGame")]
        public IActionResult DeleteGame([FromQuery] int Id)
        {
            try
            {
                _service.DeleteGame(Id);
                return Ok("Game deleted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

    }
}
