using Microsoft.AspNetCore.Mvc;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        //endpoints
        [HttpPost("Register")]//vai ser executada quando for feita uma chamada com método post na URL api barra client.
        [ProducesResponseType(typeof(ResponseClientJson), StatusCodes.Status201Created)] //esse endpoint vai devolver as inftomações que estão dentro dessas classes 
        public IActionResult Register([FromBody]RequestClientJson request) // recebendo os dados de um client da Classe Request
        {
            return Created();
        }


        [HttpPut("Update")]

        public IActionResult Update() //"update pode dar o nome que quiser desde que isso facilite o entendimento da função"
        {
            return Ok(); //atualizar cliente 
        }

        [HttpGet("Recuperar")]

        public IActionResult GetAll()
        {
            return Ok(); // rreceber os dados de todos os cliente 
        }

        [HttpGet/*("MostrarCliente")*/]
        [Route("{id}/tla/{sobrenome}")]// "id" nome que voce colocou na função - a diferença entre colocar o nome lá em cima é que nessa qui não vai deixar entar id nulo 
        public IActionResult GetById([FromRoute]Guid id, string sobrenome) // vai receber um id do tipo guid
        {
            return Ok();
        }

        [HttpDelete("Delete")]

        public IActionResult Delete()
        {
            return Ok();
        }

    }
}
