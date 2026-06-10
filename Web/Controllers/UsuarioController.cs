using DTOs.DTOsUsuario;
using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections;
using System.Net;

namespace Web.Controllers
    {
        public class UsuarioController : Controller
        {
            private string url;

            public UsuarioController(IConfiguration configuration)
            {
                url = configuration.GetValue<string>("urlBase") + "Usuario";
            }

            // ---------- LOGIN ----------
            public ActionResult Login()
            {
                return View();
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public ActionResult Login(DTOLoginUsuario dtoLogin)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    Task<HttpResponseMessage> tarea = client.PostAsJsonAsync(url + "/login", dtoLogin);
                    tarea.Wait();
                    HttpResponseMessage respuesta = tarea.Result;

                    if (respuesta.IsSuccessStatusCode)
                    {
                        DTOUsuarioLogueado usuario = JsonConvert.DeserializeObject<DTOUsuarioLogueado>(LeerContenido(respuesta));

                        HttpContext.Session.SetString("Token", usuario.Token);
                        HttpContext.Session.SetString("Rol", usuario.Rol);
                        HttpContext.Session.SetString("NombreUser", usuario.NombreUser);

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ViewBag.Error = LeerContenido(respuesta);
                    }
                }
                catch (Exception e)
                {
                    ViewBag.Error = e.Message;
                }
                return View();
            }

            // ---------- LOGOUT ----------
            public ActionResult Logout()
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }

            // ---------- LISTAR ----------
            public ActionResult Index()
            {
                IEnumerable<DTOUsuarioLogueado> lista = new List<DTOUsuarioLogueado>();
                try
                {
                    HttpClient client = new HttpClient();
                    Task<HttpResponseMessage> tarea = client.GetAsync(url);
                    tarea.Wait();
                    HttpResponseMessage respuesta = tarea.Result;

                    if (respuesta.IsSuccessStatusCode)
                    {
                        lista = JsonConvert.DeserializeObject<IEnumerable<DTOUsuarioLogueado>>(LeerContenido(respuesta));
                    }
                    else
                    {
                        ViewBag.Error = LeerContenido(respuesta);
                    }
                }
                catch (Exception e)
                {
                    ViewBag.Error = e.Message;
                }
                return View(lista);
            }

            // ---------- ALTA ----------
            public ActionResult Create()
            {
                return View();
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public ActionResult Create(DTOAltaUsuario dtoAltaUsuario)
            {
                try
                {
                    HttpClient client = ClienteConToken();   // el alta suele requerir estar logueado
                    Task<HttpResponseMessage> tarea = client.PostAsJsonAsync(url, dtoAltaUsuario);
                    tarea.Wait();
                    HttpResponseMessage respuesta = tarea.Result;

                    if (respuesta.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ViewBag.Error = LeerContenido(respuesta);
                    }
                }
                catch (Exception e)
                {
                    ViewBag.Error = e.Message;
                }
                return View(dtoAltaUsuario);
            }

            // ---------- HELPERS ----------
            private HttpClient ClienteConToken()
            {
                HttpClient client = new HttpClient();
                string token = HttpContext.Session.GetString("Token");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }
                return client;
            }

            private string LeerContenido(HttpResponseMessage respuesta)
            {
                Task<string> tarea = respuesta.Content.ReadAsStringAsync();
                tarea.Wait();
                return tarea.Result;
            }
        }
    }
