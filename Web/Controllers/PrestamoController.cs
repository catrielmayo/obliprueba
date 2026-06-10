using DTOs.DTOsPrestamo;
using DTOs.DTOsEquipo;
using DTOs.DTOsPrestamo;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DTOs.DTOsUsuario;


namespace Web.Controllers
{
    public class PrestamoController : Controller
    {
        private string url = "";
        private string urlEquipo = "";
        private string urlUsuario = "";

        public PrestamoController(IConfiguration configuration)
        {
            url = configuration.GetValue<string>("urlBase") + "Prestamo";
            urlEquipo = configuration.GetValue<string>("urlBase") + "Equipo";
            urlUsuario = configuration.GetValue<string>("urlBase") + "Usuario";
        }
        

        private string LeerContenido(HttpResponseMessage respuesta)
        {
            Task<string> tarea = respuesta.Content.ReadAsStringAsync();
            tarea.Wait();
            return tarea.Result;
        }

        // Cliente con el token JWT adjunto (para los endpoints que leen el usuario del token)
        private HttpClient ClienteConToken()
        {
            HttpClient client = new HttpClient();
            string token = HttpContext.Session.GetString("Token");   // ajustá la key a como guardes el token en el login
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        // ---------- ALTA DE PRÉSTAMO ----------
        // GET: muestra el form, trayendo los equipos para el combo
        public ActionResult Create()
        {
            DTOAltaPrestamo dto = new DTOAltaPrestamo();
            try
            {
                HttpClient client = new HttpClient();

                // 1) Usuarios (para el combo de socios)
                Task<HttpResponseMessage> tareaU = client.GetAsync(urlUsuario);
                tareaU.Wait();
                HttpResponseMessage respuestaU = tareaU.Result;
                if (respuestaU.IsSuccessStatusCode)
                {
                    dto.Usuarios = JsonConvert.DeserializeObject<IEnumerable<DTOUsuarioLogueado>>(LeerContenido(respuestaU));
                }
                else
                {
                    ViewBag.Mensaje = LeerContenido(respuestaU);
                }

                // 2) Equipos (para los checkboxes)
                Task<HttpResponseMessage> tareaE = client.GetAsync(urlEquipo);
                tareaE.Wait();
                HttpResponseMessage respuestaE = tareaE.Result;
                if (respuestaE.IsSuccessStatusCode)
                {
                    dto.Equipos = JsonConvert.DeserializeObject<IEnumerable<DTOListadoEquipo>>(LeerContenido(respuestaE));
                }
                else
                {
                    ViewBag.Mensaje = LeerContenido(respuestaE);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            return View(dto);
        }

        // POST: manda el alta a la API (con token, porque audita con el coordinador del token)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DTOAltaPrestamo dto)
        {
            try
            {
                HttpClient client = ClienteConToken();
                Task<HttpResponseMessage> tarea = client.PostAsJsonAsync(url, dto);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Create));
                }
                else
                {
                    ViewBag.Mensaje = LeerContenido(respuesta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            return View(dto);
        }

        // ---------- DEVOLUCIÓN: paso 1, usuarios con préstamo activo ----------
        // GET api/Prestamo/ListaUsuariosPrestamo
        public ActionResult UsuariosConPrestamo()
        {
            IEnumerable<DTOUsuarioLogueado> lista = new List<DTOUsuarioLogueado>();
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/ListaUsuariosPrestamo");
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = LeerContenido(respuesta);
                    lista = JsonConvert.DeserializeObject<IEnumerable<DTOUsuarioLogueado>>(datos);
                }
                else
                {
                    ViewBag.Mensaje = LeerContenido(respuesta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            return View(lista);
        }

        // ---------- DEVOLUCIÓN: paso 2, préstamos de un usuario ----------
        // GET api/Prestamo/{id}
        public ActionResult PrestamosDeUsuario(int id)
        {
            IEnumerable<DTOListadoPrestamo> lista = new List<DTOListadoPrestamo>();
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/" + id);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = LeerContenido(respuesta);
                    lista = JsonConvert.DeserializeObject<IEnumerable<DTOListadoPrestamo>>(datos);
                }
                else
                {
                    ViewBag.Mensaje = LeerContenido(respuesta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            return View(lista);
        }

        // ---------- DEVOLUCIÓN: paso 3, devolver ----------
        // PUT api/Prestamo/{id}  (con token, audita con el coordinador)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Devolver(int id)
        {
            try
            {
                HttpClient client = ClienteConToken();
                // el endpoint pide un body [FromBody], aunque no lo use → mando uno vacío
                Task<HttpResponseMessage> tarea = client.PutAsJsonAsync(url + "/" + id, new DTOListadoPrestamo());
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (!respuesta.IsSuccessStatusCode)
                {
                    ViewBag.Mensaje = LeerContenido(respuesta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            return RedirectToAction(nameof(UsuariosConPrestamo));
        }

        // ---------- MIS PRÉSTAMOS (usuario logueado) ----------
        // GET api/Prestamo/ListaPrestamosUsuario  (con token)
        public ActionResult MisPrestamos()
        {
            IEnumerable<DTOListadoPrestamo> lista = new List<DTOListadoPrestamo>();
            try
            {
                HttpClient client = ClienteConToken();
                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/ListaPrestamosUsuario");
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = LeerContenido(respuesta);
                    lista = JsonConvert.DeserializeObject<IEnumerable<DTOListadoPrestamo>>(datos);
                }
                else
                {
                    ViewBag.Mensaje = LeerContenido(respuesta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            return View(lista);
        }
    }
}