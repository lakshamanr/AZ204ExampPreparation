
namespace CustomConnector
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
           
            app.UseSwagger(x=>x.SerializeAsV2=true);
            app.UseSwaggerUI(ui =>
                                 ui.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1")
                             );
            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();


            app.MapControllers();

            app.Run();
        }
    }
}
