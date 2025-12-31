using Microsoft.AspNetCore.Mvc;


//asp.net is a framework for building web applications and APIs using C# and .NET.
//ApiController attribute indicates that the controller responds to web API requests.
//with the help of asp.net we can create RESTful APIs that can be consumed by various clients such as web browsers, mobile apps, and other services.

namespace WebApp.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class studentController:ControllerBase


    {

        public studentController()
        {

        }

        [HttpGet]
        [Route("studentname")]
        public string studentname()
        {
            return "Bhanu prakash";
 
                
        }

        [HttpGet]
        [Route("studentId")]
        public int studentId()
        {
           return 15;
        }


        [HttpGet]
        [Route("studentIsmarried")]

        public bool studentIsmarried()
        {
            return false;
        }




    }
}

//https://localhost:7103/api/student/studentId


