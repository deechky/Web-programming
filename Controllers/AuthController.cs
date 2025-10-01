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
        private string korisniciPath = System.Web.HttpContext.Current.Server.MapPath("~/Data/korisnici.json");

        private List<UserModel> UcitajKorisnike()
        {
            var json = System.IO.File.ReadAllText(korisniciPath);

            // 🔹 Ovde kažemo da očekujemo dd/MM/yyyy format
            var settings = new JsonSerializerSettings
            {
                DateFormatString = "dd/MM/yyyy"
            };

            return JsonConvert.DeserializeObject<List<UserModel>>(json, settings);
        }

        private void SacuvajKorisnike(List<UserModel> korisnici)
        {
            var settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                DateFormatString = "dd/MM/yyyy"
            };

            var json = JsonConvert.SerializeObject(korisnici, settings);
            System.IO.File.WriteAllText(korisniciPath, json);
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
                return RedirectToAction("Lista", "Arrangement");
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

        // GET: Register stranica
        public ActionResult Register()
        {
            return View();
        }

        // POST: Register akcija
        [HttpPost]
        public ActionResult Register(UserModel noviKorisnik)
        {
            var korisnici = UcitajKorisnike();

            if (korisnici.Any(u => u.KorisnickoIme == noviKorisnik.KorisnickoIme))
            {
                ViewBag.Error = "Korisničko ime već postoji!";
                return View();
            }

            noviKorisnik.Uloga = Uloga.Turista;
            noviKorisnik.KreiraniAranzmani = new List<ArrangementModel>();

            korisnici.Add(noviKorisnik);
            SacuvajKorisnike(korisnici);

            Session["User"] = noviKorisnik;
            return RedirectToAction("Lista", "Arrangement");
        }
    }
}
