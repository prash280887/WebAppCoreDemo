namespace WebAppCoreDemo.Controllers
{
    public class MyCustomLogMiddlware
    {
        RequestDelegate _next;
        public MyCustomLogMiddlware(RequestDelegate next)
        {

            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                _next(httpContext);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                await httpContext.Response.WriteAsync("Error Occurred");

            }

        }
    }
}

