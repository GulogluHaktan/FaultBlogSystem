using System.Net;
using System.Text.RegularExpressions;
using Markdig;

namespace FaultBlogSystem.Services;

public partial class MarkdownService
{
    private readonly MarkdownPipeline _pipeline = new MarkdownPipelineBuilder().Build();

    public string ToSafeHtml(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return string.Empty;
        }

        // Encode raw HTML first; Markdown syntax such as **bold** still works, but tags/scripts do not.
        var encodedMarkdown = WebUtility.HtmlEncode(markdown);
        var html = Markdown.ToHtml(encodedMarkdown, _pipeline);
        return UnsafeHrefRegex().Replace(html, "href=\"#\"");
    }

    [GeneratedRegex("href=\"\\s*(javascript|data):[^\"]*\"", RegexOptions.IgnoreCase)]
    private static partial Regex UnsafeHrefRegex();
}
