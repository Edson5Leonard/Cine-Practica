using Microsoft.AspNetCore.Mvc;
using System.Diagnostics; //Para imprimir mensaje ne consola
using Cinestar.Models;
using NuGet.Protocol.Plugins; //Para usar modelos como ErrorViewModel

namespace CineStar_.Controllers
{
    //Creamos el controlador Cinecoontrollles que heredara Controller
    public class CineController : Controller
    {
        
        //Logger para registro mensajes
        private readonly ILogger<CineController> logger;

        //Objeto DAO para adccede la base de datos 
        private readonly dao.daoCine _daoCine;

        //Contructos para controllador va ejecutar al iniciar
        public CineController(ILogger<CineController> logger, IConfiguration configuration)
        {
            _logger = logger; //guaradara el logger

            //Creacion de dao se pasar a configuration

            _daoCine = new dao.daoCine(configuration);
        }

        public IActionResult Inicio()
        {
            //Retornar la vista Inicio
            return View();
        }

        //Listar los cines
        public IActionResult verCines()
        {
            var listarCine = _daoCine.getVerCines();
            return View(listarCine);
        }
        
        public IActionResult verCine(int idCine)
        {
            var cine = _daoCine.getCine(idCine);

            ViewBag.lstCineTarifas = _daoCine.getCineTarifas(idCine);

            ViewBag.lstCinePeliculas = _daoCine.getCinePeliculas(idCine);

            return View(cine);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]]

        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            });
        }
    }
}
