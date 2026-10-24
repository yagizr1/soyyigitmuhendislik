using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;

namespace NatraERP.Service.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext)
        {
            if (httpContext.Request.Path.ToString().Contains("swagger"))
            {
                return _next(httpContext);
            }

            if (httpContext.Request.Headers["authorization"].ToString() == null ||
                httpContext.Request.Headers["authorization"].ToString() != "Bearer bmF0cmE6TkB0cmEyMDIwXw==")
            {
                httpContext.Response.ContentType = "application/json";
                httpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

                JObject jObject = new JObject
                {
                    ["StatusCode"] = httpContext.Response.StatusCode,
                    ["Message"] = "Geçersiz Token!"
                };

                return httpContext.Response.WriteAsync(jObject.ToString());
            }

            return _next(httpContext);
        }
    }

    public class ErrorResultModel
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class AuthMiddlewareExtensions
    {
        public static IApplicationBuilder UseAuthMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthMiddleware>();
        }
    }
}
