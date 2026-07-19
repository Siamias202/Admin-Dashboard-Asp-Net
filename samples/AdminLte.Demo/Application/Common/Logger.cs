using System.Diagnostics;
using Serilog;

namespace AdminLte.Demo.Application.Common
{
    public class Logger
    {
        private readonly RequestDelegate _next;

        public Logger(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var sw = Stopwatch.StartNew();

            try
            {

                await _next(context);
                sw.Stop();

                Log.Information(
                    "HTTP {Method} {Path} → {StatusCode} in {ElapsedMs} ms",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    sw.ElapsedMilliseconds);

            }
            catch (Exception ex)
            {
                sw.Stop();
                Log.Error(
                    ex,
                    "HTTP {Method} {Path} → ERROR in {ElapsedMs} ms",
                    context.Request.Method,
                    context.Request.Path,
                    sw.ElapsedMilliseconds);

                throw;



            }
        }
    }
}
