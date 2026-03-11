namespace WebAppCoreDemo.Controllers
{
    public class MyCustomAuthMiddleware 
    {
    
        private readonly RequestDelegate _next;
        public MyCustomAuthMiddleware(RequestDelegate next) { 
        
            _next = next;
        }
        
        public async Task InvokeAsync(HttpContext httpContext)
        {
            var token = "no token";
            if (!String.IsNullOrEmpty(httpContext.Request.Headers["Authorization"]))
            {
                token = httpContext.Request.Headers["Authorization"].ToString();
            }
              var bearer = token.Split(" ")[0];

          //  _log.LogInformation("bearer : " + bearer);
            Console.WriteLine("InvokeAsync " + bearer);

             _next(httpContext);
        }



    }
}
