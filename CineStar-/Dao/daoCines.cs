using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;
using WebCineStar.Controllers.db;
using WebCineStar.Model;

namespace CineStar_.Dao
{
    public class DaoCines
    {
        private readonly IConfiguration _configuration;

        clsDB clsDB;

        public DaoCines(IConfiguration configuration)
        {
            this.configuration = configuration;

            _configuration = configuration;

            String cadenaConetion = Configuration GetConectionString("cn.CineStar");

            this.clsDB = new clsDB(cadenaConetion);
        }

        internal List<Cine> GetVerCine()
        {
            clsDB.Sentencia("sp_getCines ");

            return new Cine().getList(clsDB.getRegistro());
        }

        internal List<daoCine> getVerCines(int id)
        {
            clsDB_sentecial("sp_getCines " + id);

            return new Cine().getList(clsDB).getList(clsDB).getList(id);
        }
    }
}
