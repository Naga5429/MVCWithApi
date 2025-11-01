using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_CRUD.Interface;
using MVC_CRUD.Models;
using MVC_CRUD.Service;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;



namespace MVC_CRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILoginServicecs loginService;
        private readonly IGuid guid1;
        private readonly IGuid guid2;
        public HomeController(ILoginServicecs _loginService,IGuid _guid) {
            loginService = _loginService;
            guid1 = _guid;
            guid2 = _guid;
          
        }
        public string appsettings = "D:\\MVC\\MVC-CRUD_111025\\MVC_CRUD\\appsettings.json";
       // LoginService loginService = new LoginService();
        private readonly ILogger<HomeController> _logger;
      //  public readonly ILoginServicecs loginService;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
           
        //}

        public IActionResult Index()
        {
            try
            {
                Console.WriteLine(Environment.MachineName);
                Console.WriteLine(Environment.UserName);
                Console.WriteLine(Environment.OSVersion);
                Console.WriteLine(Environment.CurrentDirectory);

                TestMethod();
                Console.WriteLine("sss");
            }
            catch (Exception ex) {
                Common.WriteLog(ex.Message,"Index");
            }
           // ViewData["UserDtls"] = dd.UserName;
            return View();
        }
        public ActionResult Login()
        {
            Console.WriteLine(Directory.GetCurrentDirectory());
            Console.WriteLine(guid1.GetGuid());
            Console.WriteLine(guid2.GetGuid());
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginReq Req)
        {
            var ss=JsonConvert.SerializeObject(Req);
            dynamic des=JsonConvert.DeserializeObject(ss);
            var hbh = des.UserName;
           // JObject hh = JObject.Parse(des)["UserName"].ToString();
            return RedirectToAction("CreateUser");
        }
        public UserDtls GetUserById(int id)
        {
            var ss = new List<SqlParameter>
            {
                new SqlParameter("@UserID",id)
            };
            //var dd = loginService.GetDataUsingDataSet("SP_GetUserDtls", ss);
            var dd = loginService.GetDataUsingDataTable("SP_GetUserDtls", ss);
            var we = new UserDtls();
            if (dd.Rows.Count > 0)
            {
                we = new UserDtls
                {

                    UserName = dd.Rows[0]["UserName"].ToString(),
                    Phone = dd.Rows[0]["Phone"].ToString(),
                    Email = dd.Rows[0]["EmailID"].ToString(),
                    UserId = (int)dd.Rows[0]["UserId"]
                };
            }
            return we;
        }

        public IActionResult Privacy()
        {
            
            return View();
        }
        public int TestMethod()
        {
            try
            {
                int a = 1;
                int b = 0;
                int c = a / b;
                return c;
            }
            catch(Exception ex)
            {
                Common.WriteLog(ex.Message, "TestMethod");
            }
            return 0;
        }
        public ActionResult EditUser(int id)
        {
            var ss = GetUserById(id);
            return View(ss);
        }
        public ActionResult UpdateUser(UserDtls Df)
        {
            var sss = new List<SqlParameter> { 
                new SqlParameter("@UserId",Df.UserId) ,
                 new SqlParameter("@UserName",Df.UserName) ,
                  new SqlParameter("@UserEmail",Df.Email) 

            };
            var ss = Common.SqlHelperInsert("SP_EditUser", sss);
            return RedirectToAction("CreateUser");
        }
        public string UpdateUserByID()
        {
            return "";
        }
        public ActionResult DeleteUser(int id)
        {
            var ww = new List<SqlParameter> { new SqlParameter("@UserId", id) };
            var ss = Common.SqlHelperInsert("Sp_DeleteUser", ww);
            return RedirectToAction("CreateUser");
        }
        public IActionResult CreateUser()
        {
            var dd = loginService.GetDataUsingDataSet("SP_GetUserDtls");
            var we = new List<UserDtls>();
            if (dd.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dd.Tables[0].Rows.Count; i++){
                    we.Add(new UserDtls
                    {
                        UserId = (int)dd.Tables[0].Rows[i]["UserId"],
                        UserName = dd.Tables[0].Rows[i]["UserName"].ToString(),
                        Phone = dd.Tables[0].Rows[i]["Phone"].ToString(),
                        Email = dd.Tables[0].Rows[i]["EmailID"].ToString(),
                    }
                    );
                }
            }
            ViewBag.ShowForm = false;
            return View(we);
        }
        [HttpPost]
        public IActionResult InsertUser(CreateUser User)
        {
            var cc = new List<SqlParameter>
            {
                new SqlParameter("@UserName",User.UserName),
                new SqlParameter("@UserPassword",User.Password)
            };
            var gg = loginService.InsertUser("SP_InsertUser", cc);
            return RedirectToAction("CreateUser");
        }
        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file selected" });

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadedFiles");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { message = "File uploaded successfully!" });
        }


        public ActionResult Test()
        {
            ViewBag.ShowForm = true;
            return View("InsertUser");
        }
        public ActionResult InsertUser()
        {
            return View();
        }
        public string CallOneApiToAnother()
        {
            var ss = new HttpClient();
            var dd = ss.GetAsync("");
            
            return "";
        }
      public string TestUploadFile()
        {
            var ss = HttpContext.Request.Form.Files[0];
            var dd = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot","UploadedFiles");
            //using(var ww=new FileStream(ss, System.IO.FileMode.Create))
            //{

            //}

            return "";
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
