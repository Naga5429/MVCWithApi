using MVC_CRUD.Models;
using Microsoft.SqlServer;

using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Data;
using MVC_CRUD.Interface;

namespace MVC_CRUD.Service
{
    public class LoginService:ILoginServicecs
    {
        public LoginService() { }
        public string ConnectionString = "Data";
        public UserDtls GetDataUsingDR()
        {
            try
            {


                var ss = new UserDtls();
                using (SqlConnection con = new SqlConnection(Common.ConString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Select * from Student", con);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {

                        ss = new UserDtls {  UserName = dr["Name"].ToString() };

                    }

                }
                return ss;
            }
            catch(Exception ex) 
            { 
             throw ex;
            };

            
        }
        public DataSet GetDataUsingDataSet(string SpName,List<SqlParameter> Params=null)
        {
           
            var ss=Common.SQLHelper(SpName, Params);
            return ss;
        }
        public DataTable GetDataUsingDataTable(string SpName, List<SqlParameter> Params = null)
        {

            var ss = Common.FetchUsingDataTable(SpName, Params);
            return ss;
        }
        public int InsertUser(string SpName,List<SqlParameter> Params=null)
        {
            var ss = Common.SqlHelperInsert(SpName, Params);
            return ss;
        }
    }
}
