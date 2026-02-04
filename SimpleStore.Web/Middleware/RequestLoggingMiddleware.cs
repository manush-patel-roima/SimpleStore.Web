using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace SimpleStore.Web.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        public RequestLoggingMiddleware(RequestDelegate next) {
            _next = next; 
        }
        public async Task Invoke(HttpContext context)
        {
            Console.WriteLine($"Request received at {DateTime.Now}");
            await _next(context);
        }
    }
}
