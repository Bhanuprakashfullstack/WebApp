namespace WebApp.Middleware
{

    /// <summary>
    /// middleware is nothing but help us to handle request and response
    /// we can create our own middleware to handle request and response
    /// we can create a class and implement the Invoke or InvokeAsync method
    /// with the help delegate we can call the next middleware in the pipeline
    /// 

    public class HttpcontextMiddleware
    {
        RequestDelegate _next;

        public HttpcontextMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("These is Middleware");


            //var headers = context.Request.Headers;
            //var body = context.Request.Body;
            //var path = context.Request.Path;



            await _next(context);

            Console.WriteLine($"Stauscode:{context.Response.StatusCode}");
        }

        


    }






























    //public class HttpcontextMiddleware
    //{
    //    RequestDelegate _next;
    //    public HttpcontextMiddleware(RequestDelegate next)
    //    {
    //        _next = next;
    //    }


    //    public async Task InvokeAsync(HttpContext context)
    //    {

    ////        var headers = context.Request.Headers;
    ////        var body = context.Request.Body;
    ////        var path = context.Request.Path;

    //        await _next(context);
    //    }
    //}
}
