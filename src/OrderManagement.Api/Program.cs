using OrderManagement.Api.Extensions;
using OrderManagement.Infrastructure;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiServices(builder.Configuration, builder.Environment);
var app = builder.Build();

app.UseCustomMiddleware();
app.UseHttpsRedirection();
app.UseCors(OrderManagement.Api.Extensions.ServiceCollectionExtensions.DefaultCorsPolicyName);
app.UseSwaggerDocumentation();
app.MapControllers();

await app.RunAsync().ConfigureAwait(false);
