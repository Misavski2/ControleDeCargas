using ControleDeCargas.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace ControleDeCargas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TreinoController : ControllerBase
    {
        private static List<Carga> Lista = new List<Carga>(); //Uma Lista que armazenara os dados, sendo estatica em cada request http.

        [HttpGet]
        public IActionResult VerLista() //Metodo GET "VerLista()" que retornar um 200 OK e o conteudo da Lista.
        {
            return Ok(Lista);
        }

        [HttpPost]
        public IActionResult Adicionar([FromBody] Carga novaCarga)
        {
            novaCarga.Id = Guid.NewGuid(); //Criar o Id do item adicionado
            Lista.Add(novaCarga);//Adiciona em nossa lista o novo item

            return Created($"/api/treino/{novaCarga.Id}", novaCarga); //Retorna
        }

        [HttpDelete("{id}")]
        public IActionResult Remover(Guid id)
        {
            var removerItem = Lista.FirstOrDefault(x => x.Id == id); //Procura pelo id inserido e compara com o x.Id que esta em Lista<>

            if (removerItem == null)
            {
                return NotFound("Treino não encontrado!");
            }

            Lista.Remove(removerItem);

            return NoContent(); //A remoçao da certo porem nao precisa retornar nada visual "NoContent".
        }
        
    }
}
