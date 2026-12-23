using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace Contelva.Controllers;

/// <summary>Sends visitors of the API root to Swagger in development and to the web everywhere else.</summary>
public class HomeController(IWebHostEnvironment environment, IConfiguration configuration) : AbpController
{
    public ActionResult Index()
    {
        return Redirect(environment.IsDevelopment() ? "~/swagger" : configuration["App:ClientUrl"]!);
    }
}
