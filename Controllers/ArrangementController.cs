using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Controllers
{
    public class ArrangementController : Controller
    {
        private string putovanjaPath = System.Web.HttpContext.Current.Server.MapPath("~/Data/putovanja.json");

        private List<ArrangementModel> UcitajPutovanja()
        {
            var json = System.IO.File.ReadAllText(putovanjaPath);
            return JsonConvert.DeserializeObject<List<ArrangementModel>>(json);
        }

        // GET: Arrangement/Lista
        public ActionResult Lista()
        {
            var putovanja = UcitajPutovanja();
            return View(putovanja);
        }

        public ActionResult Detalji(int id)
        {
            var putovanja = UcitajPutovanja();
            var aranzman = putovanja.FirstOrDefault(a => a.Id == id);

            if (aranzman == null)
            {
                return HttpNotFound();
            }

            return View(aranzman);
        }
    }
}
