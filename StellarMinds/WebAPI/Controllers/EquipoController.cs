using CasosDeUso.DTOs.DTOsEquipo;
using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUEquipo;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamo;
using LogicaAplicacion.CasosUsoEquipo;
using LogicaAplicacion.CasosUsoPrestamo;
using LogicaNegocio.Enumerados;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipoController : ControllerBase
    {

        public ICUListarEquipos CUListarEquipos { get; set; }
        public ICUBuscarEquipo CUBuscarEquipo { get; set; }
        public ICUEditarEquipo CUEditarEquipo { get; set; }
        public ICUEliminarEquipo CUEliminarEquipo { get; set; }
        public ICUAltaCamara CUAltaCamara { get; set; }
        public ICUAltaMontura CUAltaMontura { get; set; }
        public ICUAltaTelescopio CUAltaTelescopio { get; set; }
        public ICUAltaOcular CUAltaOcular { get; set; }




        public EquipoController(ICUListarEquipos cuListarEquipos, ICUBuscarEquipo cuBuscarEquipo, ICUEditarEquipo cuEditarEquipo, ICUEliminarEquipo cuEliminarEquipo, ICUAltaCamara cuAltaCamara, ICUAltaMontura cuAltaMontura, ICUAltaTelescopio cuAltaTelescopio, ICUAltaOcular cuAltaOcular)
        {
            CUListarEquipos = cuListarEquipos;
            CUBuscarEquipo = cuBuscarEquipo;
            CUEditarEquipo = cuEditarEquipo;
            CUEliminarEquipo = cuEliminarEquipo;
            CUAltaCamara = cuAltaCamara;
            CUAltaMontura = cuAltaMontura;
            CUAltaTelescopio = cuAltaTelescopio;
            CUAltaOcular = cuAltaOcular;

        }

        // GET: api/<EquipoController>
        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                IEnumerable<DTOListadoEquipo> listaEquipos = CUListarEquipos.Ejecutar();
                return Ok(listaEquipos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        // GET api/<EquipoController>/5
        [HttpGet("{id}")]
        public IActionResult FindEquipoById(int id)
        {
            DTOListadoEquipo dtoEquipo = new DTOListadoEquipo();
            try
            {
                DTOListadoEquipo dtoListadoEquipo = CUBuscarEquipo.Ejecutar(id);
                dtoEquipo = dtoListadoEquipo;
                return Ok(dtoEquipo);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/<EquipoController>/5
        [HttpPut("{id}")]
        public IActionResult Edit([FromBody] DTOListadoEquipo dtoEquipo, int id)
        {
            try
            {
                CUEditarEquipo.Ejecutar(id, dtoEquipo);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<UsuarioController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                CUEliminarEquipo.Ejecutar(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }


        // POST api/<UsuarioController>
        [HttpPost("camara")]
        public IActionResult AltaCamara([FromBody] DTOAltaCamara dtoCamara)
        {
            try
            {
                CUAltaCamara.Ejecutar(dtoCamara);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        // POST api/<UsuarioController>
        [HttpPost("montura")]
        public IActionResult AltaMontura([FromBody] DTOAltaMontura dtoMontura)
        {
            try
            {
                CUAltaMontura.Ejecutar(dtoMontura);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        // POST api/<UsuarioController>
        [HttpPost("ocular")]
        public IActionResult AltaOcular([FromBody] DTOAltaOcular dtoOcular)
        {
            try
            {
                CUAltaOcular.Ejecutar(dtoOcular);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        // POST api/<UsuarioController>
        [HttpPost("telescopio")]
        public IActionResult AltaTelescopio([FromBody] DTOAltaTelescopio dtoTelescopio)
        {
            try
            {
                CUAltaTelescopio.Ejecutar(dtoTelescopio);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpGet("tiposmontura")]
        public IActionResult TiposMontura()
        {
            return Ok(Enum.GetNames(typeof(TipoMontura)));   // ["Ecuatorial", "Hibrida", "Azimutal"]
        }

    }
}

