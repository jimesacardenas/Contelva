using System.Text.Encodings.Web;
using Contelva.Localization;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.Extensions.Localization;

namespace Contelva.Components;

/// <summary>Shows the demo notice on the pages served by the API, such as sign-in. Angular has its own footer.</summary>
public class DemoNoticeViewComponent(IStringLocalizer<ContelvaResource> localizer) : ViewComponent
{
    public IViewComponentResult Invoke() => new HtmlContentViewComponentResult(new HtmlString(Html(localizer)));

    public static string Html(IStringLocalizer<ContelvaResource> localizer) =>
        $"<p class=\"demo-notice\">{HtmlEncoder.Default.Encode(localizer["DemoNotice"])}</p>";
}
