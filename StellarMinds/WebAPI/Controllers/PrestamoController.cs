using CasosDeUso.DTOs.DTOsAuditoria;
using CasosDeUso.DTOs.DTOsPrestamo;
using CasosDeUso.DTOs.DTOsUsuario;
using CasosDeUso.InterfacesCasosDeUso.ICUAuditoria;
using CasosDeUso.InterfacesCasosDeUso.ICUPrestamo;
using CasosDeUso.InterfacesCasosDeUso.ICUUsuario;
using LogicaAplicacion.CasosUsoAuditoria;
using LogicaAplicacion.CasosUsoPrestamo;
using LogicaAplicacion.CasosUsoUsuario;
using LogicaNegocio.EntidadesNegocio;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrestamoController : ControllerBase
    {

        public ICUAltaPrestamo CUAltaPrestamo { get; set; }
        public ICUListarUsuarioConPrestamoActivo CUListarUsuarioConPrestamoActivo { get; set; }
        public ICUListarPrestamosDeUsuario CUListarPrestamosDeUsuario { get; set; }
        public ICUDevolucionPrestamo CUDevolucionPrestamo { get; set; }
        public ICURegistroAuditoria CURegistroAuditoria { get; set; }
        public ICUListarPrestamosUsuarioLogueado CUListarPrestamosUsuarioLogueado { get; set; }


        public PrestamoController(ICUAltaPrestamo cuAltaPrestamo, ICUListarUsuarioConPrestamoActivo cuListarUsuarioConPrestamoActivo, ICUListarPrestamosDeUsuario cuListarPrestamosDeUsuario, ICUDevolucionPrestamo cuDevolucionPrestamo, ICURegistroAuditoria cuRegistroAuditoria, ICUListarPrestamosUsuarioLogueado cuListarPrestamosUsuarioLogueado)
        {
            CUAltaPrestamo = cuAltaPrestamo;
            CUListarUsuarioConPrestamoActivo = cuListarUsuarioConPrestamoActivo;
            CUListarPrestamosDeUsuario = cuListarPrestamosDeUsuario;
            CUDevolucionPrestamo = cuDevolucionPrestamo;
            CURegistroAuditoria = cuRegistroAuditoria;
            CUListarPrestamosUsuarioLogueado = cuListarPrestamosUsuarioLogueado;
        }



        // GET: api/<PrestamoController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }


        //Listar los prestamos del usuario 
        // GET api/<PrestamoController>/5
        [HttpGet("{id}")]
        public IActionResult ListarPrestamosDeUsuario(int id)
        {
            try
            {
                IEnumerable<DTOListadoPrestamo> lista = CUListarPrestamosDeUsuario.Ejecutar(id);
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        //Listar los usuarios con prestamo activo

        [HttpGet("ListaUsuariosPrestamo")]

        public IActionResult ListarUsuariosConPrestamo()
        {

            try
            {
                IEnumerable<DTOUsuarioLogueado> lista = CUListarUsuarioConPrestamoActivo.Ejecutar();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST api/<PrestamoController>
        //Alta de prestamo
        [HttpPost]
        public IActionResult Post([FromBody] DTOAltaPrestamo dtoAltaPrestamo)
        {
            try
            {
                int prestamoId = CUAltaPrestamo.Ejecutar(dtoAltaPrestamo);

                string nombreUser = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)?.Value

                 ?? User.FindFirst(ClaimTypes.Email)?.Value;

                DTOAuditoria dtoAuditoria = new DTOAuditoria()
                {
                    Tipo = "Alta de préstamo",
                    CoordinadorUser = nombreUser,
                    PrestamoId = prestamoId
                };

                CURegistroAuditoria.Ejecutar(dtoAuditoria);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString()); 
            }
        }


        // PUT api/<PrestamoController>/5
        //Devolucion de prestamo
        [HttpPut("{id}")]
        public IActionResult DevolverPrestamo(int id, [FromBody] DTOListadoPrestamo dtoLis)
        {
            try
            {
                CUDevolucionPrestamo.Ejecutar(id);

                string nombreUser = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)?.Value

                 ?? User.FindFirst(ClaimTypes.Email)?.Value;

                DTOAuditoria dtoAuditoria = new DTOAuditoria()
                {
                    Tipo = "Devolución de préstamo",
                    CoordinadorUser = nombreUser,
                    PrestamoId = id
                };

                CURegistroAuditoria.Ejecutar(dtoAuditoria);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<PrestamoController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }


        [HttpGet("ListaPrestamosUsuario")]

        public IActionResult ListarPrestamosDelUsuario()
        {

            try
            {
                string nombreUser = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)?.Value

                                ?? User.FindFirst(ClaimTypes.Email)?.Value;


                IEnumerable<DTOListadoPrestamo> lista = CUListarPrestamosUsuarioLogueado.Ejecutar(nombreUser);
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
     