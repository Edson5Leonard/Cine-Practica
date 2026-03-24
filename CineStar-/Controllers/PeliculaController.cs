using Microsoft.AspNetCore.Mvc; //Libreria para controlladores

namespace CineStar_.Controllers
{
    public class PeliculaController : Controller
    {
        private readonly ILogger<PeliculaController> _logger;

        private readonly dao.daoPelicula _daoPelicula;

        public PeliculaController (ILogger<PeliculaController> logger, IConfiguration configuration)
        {
            _logger = logger;

            _daoPelicula = new dao.daoPelicula (configuration);
        }

        //Mostrar lista peliculas
        public IActionResult verPeliculas(int id)
        {
            return View():
        }

        //
        public IActionResult actionResult verPelicula(int Peliculas)
        {
            var oPelicula = _daoPelicula.getVerPelicula(idPelicula);

            ViewBag.Pelicula = oPelicula;

            return View();
        }

    }
}
