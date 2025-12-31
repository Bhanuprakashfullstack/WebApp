using Microsoft.AspNetCore.Mvc;
namespace WebApp.Controllers;


    [ApiController]
    [Route("api/[controller]")]
public class Httpcontextcontroller : ControllerBase
{

    public Httpcontextcontroller()
    {
        Console.WriteLine("Httpcontextcontroller instantiated");
    }



    [HttpPost]
    [Route("showcontext/{id}")]
    // https://localhost:7103/api/Httpcontext/showcontext/15?age=25&location=PDTR
    public IActionResult showcontext(
        [FromRoute] int id,
        [FromQuery] int age,
        [FromQuery] string location,
        [FromBody] userDTO userDTO,
        
        
[FromHeader(Name = "MycollegeName")] string collegeName)
    {
    
        var context= HttpContext;
        var headers=context.Request.Headers;
        var body = context.Request.Body;

        var path=context.Request.Path;
        var StatusCode=context.Response.StatusCode;
        var Method = context.Request.Method;


        HttpContext.Response.Headers.Append("x-demo-response", "These from Asp.net core");
        HttpContext.Response.Headers.Append( "x-demo-header", "successfull");
        HttpContext.Response.Headers.Append("x-college-name", collegeName);


        return Ok(new
        {
            RouteId = id,
            QueryAge = age,
            QueryLocation = location,
            UserName = userDTO.Name,
            collegeName = collegeName,
            RequestPath = path,
            RequestHeaders = headers.Keys,
            RequestMethod = Method,
            //Method = HttpContext.Request.Method,
            StatusCode=StatusCode
           
        });
    }
}



public class userDTO
{
    public string Name { get; set; }
    public string Email { get; set; }
}   









































//{
    //[ApiController]
    //[Route("api/[controller]")]
    //public class Httpcontextcontroller : ControllerBase
    //{
    ////    public Httpcontextcontroller()
    ////    {
    ////        Console.WriteLine("Httpcontextcontroller instantiated");
    ////    }



    //    [HttpPost]
    //    [Route("Showcontext/{id}")]
    //    /// https://localhost:7103/api/Httpcontext/Showcontext/5?age=25&location=NYC
    //    public IActionResult Showcontext(

    //        [FromRoute] int id,
    //        [FromQuery] int age,
    //        [FromQuery] string location,
    //        [FromBody] userDTO userDTO,
    //        [FromHeader(Name = "MycollegeName")] string collegeName)

    //    {
    //        var context = HttpContext;
    //        var headers = context.Request.Headers;
    //        //var body = context.Request.Body;
    //        var path = context.Request.Path;

    //        HttpContext.Response.Headers.Append("x-demo-response", "These from Asp.net core");
    //        HttpContext.Response.Headers.Append("x-demo-header", "successfull");


    //        return Ok(new
    //        {
    //            RouteId = id,
    //            QueryAge = age,
    //            QueryLocation = location,
    //            UserName = userDTO.Name,
    //            collegeName = collegeName,
    //            RequestPath = path,
    //            RequestHeaders = headers.Keys,

    //        });

    //    }






    //    public class userDTO
    //    {

    //        public string Name { get; set; }
    //        public string Email { get; set; }
    //    }

    //}
//}

