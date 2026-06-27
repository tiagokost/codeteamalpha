using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Codeteam.API.Response;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Codeteam.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

            AppInstance.Init(Configuration.GetConnectionString("appConn"));
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddSwaggerGen();

        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseSwagger();
            app.UseSwaggerUI(conf =>
            {
                conf.SwaggerEndpoint("/swagger/v1/swagger.json", "V1");
            });
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            _ = app.UseExceptionHandler(
            options =>
            {
                options.Run(
                    async context =>
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        context.Response.ContentType = "application/json";

                        var exceptionObject = context.Features.Get<IExceptionHandlerFeature>();
                        if (null != exceptionObject)
                        {
                            if (exceptionObject.Error is ErrorException exception)
                            {
                                //throw new ErrorException(exception.Message, exception);
                                await context.Response.WriteAsync(
                             JsonSerializer.Serialize(exception.Errors))
                         .ConfigureAwait(false);
                            }
                            else
                            {
                                await context.Response.WriteAsync(
                             JsonSerializer.Serialize(exceptionObject.Error))
                         .ConfigureAwait(false);
                            }

                            Debug.WriteLine($"Erro: {exceptionObject.Error?.Message}");
                            Debug.WriteLine($"StackTrace: {exceptionObject.Error?.StackTrace}");
                        }
                    });
            }
        );

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
