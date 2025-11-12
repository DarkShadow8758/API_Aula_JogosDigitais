using Microsoft.AspNetCore.Mvc;
using API_Aula.Model;

namespace API_Aula.Controllers
{
    [ApiController]
    public class ItemController : ControllerBase
    {
        // Simulação de um "banco" em memória
        public static List<Item> itens = new()
        {
            new Item { Id = "1", JogadorId = "1", Nome = "Espada de Ferro", Descricao = "Uma espada simples.", Dano = "10" },
            new Item { Id = "2", JogadorId = "1", Nome = "Poção de Cura", Descricao = "Restaura 20 de vida.", Dano = "0" },
            new Item { Id = "3", JogadorId = "2", Nome = "Escudo de Madeira", Descricao = "Defesa básica.", Dano = "0" }
        };

        // GET: api/itens
        [HttpGet]
        [Route("api/itens")]
        public IActionResult GetAllItens()
        {
            return Ok(itens);
        }

        // GET: api/itens/jogador/1
        [HttpGet]
        [Route("api/itens/jogador/{jogadorId}")]
        public IActionResult GetItensPorJogador(string jogadorId)
        {
            var itensJogador = itens.Where(i => i.JogadorId == jogadorId).ToList();
            return Ok(itensJogador);
        }

        // POST: api/itens
        [HttpPost]
        [Route("api/itens")]
        public IActionResult AdicionarItem([FromBody] Item novoItem)
        {
            // Gera um ID simples (incremental)
            novoItem.Id = (itens.Count + 1).ToString();
            itens.Add(novoItem);
            return Ok(novoItem);
        }

        // PUT: api/itens/1
        [HttpPut]
        [Route("api/itens/{id}")]
        public IActionResult AtualizarItem(string id, [FromBody] Item itemAtualizado)
        {
            var item = itens.FirstOrDefault(i => i.Id == id);
            if (item == null)
                return NotFound();

            item.Nome = itemAtualizado.Nome;
            item.Descricao = itemAtualizado.Descricao;
            item.Dano = itemAtualizado.Dano;
            item.JogadorId = itemAtualizado.JogadorId;
            return Ok(item);
        }

        // DELETE: api/itens/1
        [HttpDelete]
        [Route("api/itens/{id}")]
        public IActionResult DeletarItem(string id)
        {
            var item = itens.FirstOrDefault(i => i.Id == id);
            if (item == null)
                return NotFound();

            itens.Remove(item);
            return Ok();
        }
    }
}
