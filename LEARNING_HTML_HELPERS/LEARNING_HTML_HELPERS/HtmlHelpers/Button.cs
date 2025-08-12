using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LEARNING_HTML_HELPERS.HtmlHelpers;

public static class Button
{
    public static IHtmlContent ButtonFor(this IHtmlHelper htmlHelper)
    {
        string tag = """
            <div>
                <input type="submit" value="Save" class="btn btn-primary" />
            </div>
            """;

        return htmlHelper.Raw(tag);
    }

    public static IHtmlContent ButtonFor(this IHtmlHelper htmlHelper, string caption)
    {

        string tag = $"""
            <div>
                <input type="submit" value={caption} class="btn btn-primary" />
            </div>
            """;

        return htmlHelper.Raw(tag);
    }

    //public static IHtmlContent ButtonFor(this IHtmlHelper htmlHelper, string caption)
    //{
    //    TagBuilder tag = new TagBuilder("input");
    //    tag.Attributes.Add("type", "submit");
    //    tag.Attributes.Add("value", caption);
    //    // tag.Attributes.Add("id", id);

    //    //string tag = $"""
    //    //    <div>
    //    //        <input type="submit" value={caption} class="btn btn-primary" />
    //    //    </div>
    //    //    """;
        
    //    return htmlHelper.Raw(tag.ToString());
    //}
}
