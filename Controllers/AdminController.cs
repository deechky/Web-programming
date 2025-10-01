using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Controllers
{
    public class AdminController : Controller
    {
        private string korisniciPath = System.Web.HttpContext.Current.Server.MapPath("~/Data/korisnici.json");

        private List<UserModel> UcitajKorisnike()
        {
            if (!System.IO.File.Exists(korisniciPath))
                return new List<UserModel>();

            var json = System.IO.File.ReadAllText(korisniciPath);
            return JsonConvert.DeserializeObject<List<UserModel>>(json);
        }

        private void SacuvajKorisnike(List<UserModel> korisnici)
        {
            System.IO.File.WriteAllText(korisniciPath, JsonConvert.SerializeObject(korisnici, Formatting.Indented));
        }

        // Pregled i pretraga korisnika
        public ActionResult ListaKorisnika(string ime, string prezime, string uloga)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Admin)
                return RedirectToAction("Login", "Auth");

            var korisnici = UcitajKorisnike();

            if (!string.IsNullOrEmpty(ime))
                korisnici = korisnici.Where(k => !string.IsNullOrEmpty(k.Ime) &&
                                                 k.Ime.ToLower().Contains(ime.ToLower())).ToList();

            if (!string.IsNullOrEmpty(prezime))
                korisnici = korisnici.Where(k => !string.IsNullOrEmpty(k.Prezime) &&
                                                 k.Prezime.ToLower().Contains(prezime.ToLower())).ToList();

            if (!string.IsNullOrEmpty(uloga))
                korisnici = korisnici.Where(k => k.Uloga.ToString().Equals(uloga, StringComparison.OrdinalIgnoreCase)).ToList();

            return View("ListaKorisnika", korisnici);
        }

        // Dodaj menadžera
        public ActionResult DodajMenadzera()
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Admin)
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        public ActionResult DodajMenadzera(UserModel novi)
        {
            var user = (UserModel)Session["User"];
            if (user == null || user.Uloga != Uloga.Admin)
                return RedirectToAction("Login", "Auth");

            var korisnici = UcitajKorisnike();

            if (korisnici.Any(k => k.KorisnickoIme == novi.KorisnickoIme))
            {
                TempData["Error"] = "❌ Korisničko ime već postoji.";
                return RedirectToAction("DodajMenadzera");
            }

            novi.Uloga = Uloga.Menadzer;
            korisnici.Add(novi);

            SacuvajKorisnike(korisnici);

            TempData["Success"] = "✅ Uspešno dodat novi menadžer.";
            return RedirectToAction("ListaKorisnika");
        }
    }
}
