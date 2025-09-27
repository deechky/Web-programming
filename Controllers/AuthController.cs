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

            // provera da li vec postoji korisnicko ime
            if (korisnici.Any(u => u.KorisnickoIme == noviKorisnik.KorisnickoIme))
            {
                ViewBag.Error = "Korisničko ime već postoji!";
                return View();
            }

            // nova registracija uvek dobija ulogu Turista
            noviKorisnik.Uloga = Uloga.Turista;

            // dodaj u listu i sacuvaj u JSON
            korisnici.Add(noviKorisnik);
            var json = JsonConvert.SerializeObject(korisnici, Formatting.Indented);
            System.IO.File.WriteAllText(korisniciPath, json);

            // automatski loguj korisnika posle registracije
            Session["User"] = noviKorisnik;
            return RedirectToAction("Index", "Home");
        }

    }
}
