using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace SimpleStore.Web.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            context.Result = new ViewResult
            {
                ViewName = "Error"
            };

            context.HttpContext.Items["ErrorMessage"] =
                context.Exception.Message;

            context.ExceptionHandled = true;
        }
    }
}
