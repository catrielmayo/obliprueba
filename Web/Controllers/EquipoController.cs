  // ajustá al namespace donde estén tus DTOs en el proyecto Web
using DTOs.DTOsEquipo;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace Web.Controllers
{
    public class EquipoController : Controller
    {
        private string url = "";

        public EquipoController(IConfiguration configuration)
        {
            url = configuration.GetValue<string>("urlBase") + "Equipo";
        }

        private string LeerContenido(HttpResponseMessage respuesta)
        {
            Task<string> tarea = respuesta.Content.ReadAsStringAsync();
            tarea.Wait();
            return tarea.Result;
        }

        // GET: lista todos los equipos
        public ActionResult Index()
        {
            IEnumerable<DTOListadoEquipo> equipos = new List<DTOListadoEquipo>();
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.GetAsync(url);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = LeerContenido(respuesta);
                    equipos = JsonConvert.DeserializeObject<IEnumerable<DTOListadoEquipo>>(datos);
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
            return View(equipos);
        }

        // GET: un equipo por id
        public ActionResult Details(int id)
        {
            DTOListadoEquipo equipo = new DTOListadoEquipo();
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/" + id);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = LeerContenido(respuesta);
                    equipo = JsonConvert.DeserializeObject<DTOListadoEquipo>(datos);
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
            return View(equipo);
        }

        // ---------- ALTA CÁMARA ----------
        public ActionResult CreateCamara()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCamara(DTOAltaCamara dto)
        {
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.PostAsJsonAsync(url + "/camara", dto);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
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

        // ---------- ALTA MONTURA ----------
        public ActionResult CreateMontura()
        {
            DTOAltaMontura dto = new DTOAltaMontura();
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/tiposmontura");
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = LeerContenido(respuesta);
                    dto.TiposMontura = JsonConvert.DeserializeObject<IEnumerable<string>>(datos);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateMontura(DTOAltaMontura dto)
        {
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.PostAsJsonAsync(url + "/montura", dto);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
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

        // ---------- ALTA OCULAR ----------
        public ActionResult CreateOcular()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateOcular(DTOAltaOcular dto)
        {
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.PostAsJsonAsync(url + "/ocular", dto);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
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

        // ---------- ALTA TELESCOPIO ----------
        public ActionResult CreateTelescopio()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateTelescopio(DTOAltaTelescopio dto)
        {
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.PostAsJsonAsync(url + "/telescopio", dto);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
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

        // ---------- EDITAR ----------
        public ActionResult Edit(int id)
        {
            DTOListadoEquipo equipo = new DTOListadoEquipo();
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/" + id);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = LeerContenido(respuesta);
                    equipo = JsonConvert.DeserializeObject<DTOListadoEquipo>(datos);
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
            return View(equipo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, DTOListadoEquipo dto)
        {
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.PutAsJsonAsync(url + "/" + id, dto);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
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

        // ---------- ELIMINAR ----------
        public ActionResult Delete(int id)
        {
            DTOListadoEquipo equipo = new DTOListadoEquipo();
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.GetAsync(url + "/" + id);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = LeerContenido(respuesta);
                    equipo = JsonConvert.DeserializeObject<DTOListadoEquipo>(datos);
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
            return View(equipo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, DTOListadoEquipo dto)
        {
            try
            {
                HttpClient client = new HttpClient();
                Task<HttpResponseMessage> tarea = client.DeleteAsync(url + "/" + id);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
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
    }
}