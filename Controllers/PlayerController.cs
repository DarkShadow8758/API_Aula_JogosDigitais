using Microsoft.AspNetCore.Mvc;
using API_Aula.Model;

namespace API_Aula.Controllers
{
    public class PlayerController : ControllerBase
    {
        public static List<Player> players = new()
       {
           new Player { Id = "1", Vida = "1", QuantidadeItens = "0", PosicaoX = "1", PosicaoY = "33", PosicaoZ = "0"},
           new Player { Id = "123", Vida = "10", QuantidadeItens = "0", PosicaoX = "1", PosicaoY = "33", PosicaoZ = "0"},
           new Player { Id = "13", Vida = "10", QuantidadeItens = "3", PosicaoX = "1", PosicaoY = "33", PosicaoZ = "0"}
       };
        //get all       d
        [HttpGet]
        [Route("api/players")]
        public IActionResult GetPlayers()
        {
            return Ok(players);
        }
        //get by id
        [HttpGet]
        [Route("api/player/{id}")]
        public IActionResult GetPlayerById(string id)
        {
            var player = players.FirstOrDefault(a => a.Id == id);
            if (player == null)
            {
                return NotFound();
            }
            return Ok(player);
        }
        //create - post
        [HttpPost]
        [Route("api/player")]
        public IActionResult AddPlayer([FromBody] Player newPlayer)
        {
            players.Add(newPlayer);
            return Ok(newPlayer);
        }
        //update - put
        [HttpPut]
        [Route("api/player/{id}")]
        public IActionResult UpdatePlayer(string id, [FromBody] Player playerUpdated)
        {
            var player = players.FirstOrDefault(a => a.Id == id);
            if (player == null)
            {
                return NotFound();
            }
            player.Vida = playerUpdated.Vida;
            player.QuantidadeItens = playerUpdated.QuantidadeItens;
            player.PosicaoX = playerUpdated.PosicaoX;
            player.PosicaoY = playerUpdated.PosicaoY;
            player.PosicaoZ = playerUpdated.PosicaoZ;
            return Ok(player);
        }
        //delete
        [HttpDelete]
        [Route("api/player/{id}")]
        public IActionResult DeleteAluno(string id)
        {
            var player = players.FirstOrDefault(a => a.Id == id);
            if (player == null)
            {
                return NotFound();
            }
            players.Remove(player);
            return Ok();
        }
    }
}

