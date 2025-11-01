namespace MVC_CRUD.Models
{
    public class LoginResponse
    {
        public int Id {  get; set; }
        public string RequestId { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }

        public string UserType { get; set; }
    }

    public class UserDtls
    {
        public int? UserId { get; set; }
        public string UserName { get; set; }
        public string Email  { get; set; }
        public string Phone { get; set; }

    }
    public class CreateUser
    {       
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }

    }
    public partial class LoginReq
    {
        public int Id { get; set; }

        public string UserName { get; set; }
        public string Password { get; set; }
    }
    
    }
