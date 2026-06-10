using CasosDeUso.DTOs.DTOsObservacion;
using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUObservacion;
using LogicaAplicacion.CasosUsoObservacion;
using LogicaAplicacion.CasosUsoPrestamo;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObservacionController : ControllerBase
    {
        ICUAltaObservacion CUAltaObservacion { get; set; }
        ICUObtenerObjetosCelestes CUObtenerObjetosCelestes { get; set; }
        public ObservacionController(ICUAltaObservacion cuAltaObservacion, ICUObtenerObjetosCelestes cuObtenerObjetosCelestes)
        {
            CUAltaObservacion = cuAltaObservacion;
            CUObtenerObjetosCelestes = cuObtenerObjetosCelestes;
        }


        // GET: api/<ObservacionController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ObservacionController>/5
        //Obtener objetos celestes
        [HttpGet("{id}")]
        public IActionResult GetObjetosCelestes(int id)
        {
            try
            {
                IEnumerable<DTOObjetoCeleste> lista = CUObtenerObjetosCelestes.Ejecutar();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        // POST api/<ObservacionController>
        //Alta de Observacion
        [HttpPost]
        public IActionResult Post([FromBody] DTOObservacion dtoObservacion)
        {
            try
            {
                CUAltaObservacion.Ejecutar(dtoObservacion);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        // PUT api/<ObservacionController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ObservacionController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
