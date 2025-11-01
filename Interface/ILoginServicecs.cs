using MVC_CRUD.Models;
using System.Data.SqlClient;
using System.Data;
using MVC_CRUD.Service;
using System.Security.Cryptography.X509Certificates;

namespace MVC_CRUD.Interface
{
    public interface ILoginServicecs
    {
        public UserDtls GetDataUsingDR();
        public DataSet GetDataUsingDataSet(string SpName, List<SqlParameter> Params = null);
        public int InsertUser(string SpName, List<SqlParameter> Params = null);
        public DataTable GetDataUsingDataTable(string SpName, List<SqlParameter> Params = null);
    }
    public interface IGuid
    {
        public string GetGuid();
    }
    public class GuidService:IGuid
    {
        private readonly string _Guid;

             public GuidService()
            {
            _Guid = Guid.NewGuid().ToString();
            }
        public string GetGuid() { 
        return _Guid;
        }
    }
}
