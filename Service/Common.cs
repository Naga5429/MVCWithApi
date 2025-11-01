using MVC_CRUD.Models;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace MVC_CRUD.Service
{
    public static class Common
    {
        public static string ConString = "Data Source=OCS-L00058\\SQLEXPRESS;Initial Catalog=MVC_CRUD;Integrated Security=true";

        public static DataSet SQLHelper( string SpName, List<SqlParameter> Params=null)
        {
            DataSet Ds = new DataSet();
            using (SqlConnection con = new SqlConnection(Common.ConString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(SpName, con);
                cmd.CommandType = CommandType.StoredProcedure;
                if (Params!=null)
                {
                    foreach (var ss in Params)
                    {
                        cmd.Parameters.Add(ss);
                    }
                }
               
               
                SqlDataAdapter Da = new SqlDataAdapter(cmd);
               
                Da.Fill(Ds);
               

              

            }
            return Ds;
        }

        public static DataTable FetchUsingDataTable(string SpName, List<SqlParameter> Params = null)
        {
            DataTable Ds = new DataTable();
            using (SqlConnection con = new SqlConnection(Common.ConString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(SpName, con);
                cmd.CommandType = CommandType.StoredProcedure;
                if (Params != null)
                {
                    foreach (var ss in Params)
                    {
                        cmd.Parameters.Add(ss);
                    }
                }


                SqlDataAdapter Da = new SqlDataAdapter(cmd);

                Da.Fill(Ds);




            }
            return Ds;
        }







        public static int SqlHelperInsert(string SpName, List<SqlParameter > Params)
        {
            using(SqlConnection con=new SqlConnection(ConString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(SpName, con);
                cmd.CommandType = CommandType.StoredProcedure;
                if (Params != null)
                {
                    foreach(var ss in Params)
                    {
                        cmd.Parameters.Add(ss);
                    }
                }
               
                return cmd.ExecuteNonQuery();            }
           
        }

        public static dynamic GetConfigValue(string Key)
        {
            string json = System.IO.File.ReadAllText("appsettings.json");
            JObject obj = JObject.Parse(json);
            
          
                return obj["AppSettings"][Key].ToString();
           
           
            
        }
        public static void WriteLog(string Error, string MethodName)
        {
            //dynamic Logpath = null;
            //using (StreamReader sr=new StreamReader(appsettings))
            //{
            //    var sssr = sr.ReadToEnd();
            //     Logpath = JsonConvert.DeserializeObject(sssr);
            //}
            //var vv = Logpath.Appsettings.LogFolder;

            //Access the File

            var temppath = Path.Combine(Common.GetConfigValue("LogPath"), Common.GetConfigValue("LogFile"));

            var path = @"D:\MVC\MVC-CRUD_111025\MVC_CRUD\Logs";
            var file = "logs.txt";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            if (!System.IO.File.Exists(Path.Combine(path, file)))
            {
                System.IO.File.Create(Path.Combine(path, file));
            }
            else
            {
                using (StreamWriter sw = new StreamWriter(Path.Combine(path, file), true))
                {
                    sw.WriteLine($"Method Name:{MethodName} Error:{Error} on {DateTime.Now}");
                }
            }
        }
    }
}
