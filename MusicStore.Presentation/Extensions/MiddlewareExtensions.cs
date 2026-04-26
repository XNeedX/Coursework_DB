using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace MusicStore.Presentation.Extensions;

public static class MiddlewareExtensions
{
    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts(); 
        }

        app.UseHttpsRedirection(); 
        app.UseStaticFiles();      

        app.UseRouting();          

        app.UseAuthentication();
        app.UseAuthorization();    

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        return app;
    }
}