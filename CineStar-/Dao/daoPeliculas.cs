using Microsoft.CodeAnalysis.CSharp.Syntax;
using WebCinestar.Controllers.db;
using WebCinestar.Model;

namespace CineStar_.Dao
{
    public class daoPeliculas
    {
        public class adoPelicula
        {
            private readonly IConfiguration _configuration;

            clsDB clsDB;

            public daoPeliculas(IConfiguration configuration)
            {
                _configuration = configuration;


                string cadenaConnection = _configuration.GetConnectionString("cnCineStar");

                This.clsDB = new clsDB(cadenaConnection);

            }

            internal Pelicula getVerPelicula(int idPelicula)
            {
                clsDB.Sentencia("sp_getPelicula " + idPelicula);

                return new Pelicula(clsDB.getRegistro();

            }

            internal List<daoPeliculas> getVerPeliculas(int id)
            {
                clsDB.Sentencia("sp_getPeliculas " + id);

                return new Pelicula().getList(clsDB.getRegistros());
            }
        }
    }
}
