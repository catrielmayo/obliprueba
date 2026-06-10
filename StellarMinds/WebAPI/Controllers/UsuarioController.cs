using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.DTOs.DTOsUsuario;
using CasosDeUso.InterfacesCasosDeUso.ICUUsuario;
using LogicaAplicacion.CasosUsoPrestamo;
using LogicaAplicacion.CasosUsoUsuario;
using LogicaAplicacion.Mappers;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Token;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        public ICULoginUsuario LoginUsuario { get; set; }
       
        public ICUListarUsuarios CUListarUsuarios { get; set; }
        public ICUAltaUsuario CUAltaUsuario { get; set; }
        public UsuarioController(ICULoginUsuario loginUsuario, ICUListarUsuarios listarUsuarios,ICUAltaUsuario cuAltaUsuario)
        {

            LoginUsuario = loginUsuario;
            CUListarUsuarios = listarUsuarios;
            CUAltaUsuario = cuAltaUsuario;


        }


        [HttpPost("login")]

        public IActionResult Login([FromBody] DTOLoginUsuario dtoLogin)
        {
            DTOUsuarioLogueado dTOLoginUsuario = new DTOUsuarioLogueado();

            try
            {
                dTOLoginUsuario = LoginUsuario.Ejecutar(dtoLogin);
                if (dTOLoginUsuario != null)
                {
                    dTOLoginUsuario.Token = ManejadorToken.CrearToken(dTOLoginUsuario);
                    return Ok(dTOLoginUsuario);
                }
                else
                {
                    return NotFound("Los datos no son correctos");
                }
                //acá van infintios catch, cuando tengamos lsa excepciones se los agregamos
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }
        }

        //Listar Todos los usuarios
        // GET: api/<UsuarioController>
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                IEnumerable<DTOUsuarioLogueado> lista = CUListarUsuarios.Ejecutar();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        


       


        // GET api/<UsuarioController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<UsuarioController>
        [HttpPost]
        public IActionResult AltaUsuario([FromBody] DTOAltaUsuario dtoUsuario)
        {
            try
            {
                 CUAltaUsuario.Ejecutar(dtoUsuario);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        // PUT api/<UsuarioController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UsuarioController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}

//Viste que descargamos complementos para utilizar el token, al estar frezeeadas habria que volver a descargarlos no? por eso no reconoce el using