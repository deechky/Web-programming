using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Controllers
{
    public class UserController : Controller
    {
        private string usersPath = System.Web.HttpContext.Current.Server.MapPath("~/Data/korisnici.json");

        private List<UserModel> UcitajKorisnike()
        {
            if (!System.IO.File.Exists(usersPath))
                return new List<UserModel>();

            var json = System.IO.File.ReadAllText(usersPath);
            return JsonConvert.DeserializeObject<List<UserModel>>(json);
        }

        private void SacuvajKorisnike(List<UserModel> korisnici)
        {
            System.IO.File.WriteAllText(usersPath, JsonConvert.SerializeObject(korisnici, Formatting.Indented));
        }

        // GET: Profil
        public ActionResult Profil()
        {
            var user = (UserModel)Session["User"];
            if (user == null) return RedirectToAction("Login", "Auth");

            return View(user);
        }

        // POST: Profil (izmena podataka)
        [HttpPost]
        public ActionResult Profil(UserModel izmenjen)
        {
            var user = (UserModel)Session["User"];
            if (user == null) return RedirectToAction("Login", "Auth");

            var korisnici = UcitajKorisnike();
            var index = korisnici.FindIndex(u => u.KorisnickoIme == user.KorisnickoIme);
            if (index == -1) return HttpNotFound();

            // Ažuriraj podatke
            korisnici[index].Ime = izmenjen.Ime;
            korisnici[index].Prezime = izmenjen.Prezime;
            korisnici[index].Email = izmenjen.Email;
            korisnici[index].Pol = izmenjen.Pol;
            korisnici[index].DatumRodjenja = izmenjen.DatumRodjenja;

            // Sačuvaj
            SacuvajKorisnike(korisnici);

            // Osveži sesiju
            Session["User"] = korisnici[index];

            ViewBag.Poruka = "Uspešno ste ažurirali profil.";
            return View(korisnici[index]);
        }
    }
}
