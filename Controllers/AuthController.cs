using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Newtonsoft.Json;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Controllers
{
    public class AuthController : Controller
    {
        private string korisniciPath = Path.Combine(System.Web.Hosting.HostingEnvironment.MapPath("~/Data"), "korisnici.json");

        private List<UserModel> UcitajKorisnike()
        {
            var json = System.IO.File.ReadAllText(korisniciPath);
            return JsonConvert.DeserializeObject<List<UserModel>>(json);
        }

        // GET: Login stranica
        public ActionResult Login()
        {
            return View();
        }

        // POST: Login akcija
        [HttpPost]
        public ActionResult Login(string korisnickoIme, string lozinka)
        {
            var korisnici = UcitajKorisnike();
            var user = korisnici.FirstOrDefault(u => u.KorisnickoIme == korisnickoIme && u.Lozinka == lozinka);

            if (user != null)
            {
                Session["User"] = user;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Pogrešno korisničko ime ili lozinka!";
                return View();
            }
        }

        // GET: Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
