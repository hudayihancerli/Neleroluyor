namespace NelerOluyor.Shared.Models;

public class LinkResource(string rel, string href, string method)
{
    public string Rel { get; set; } = rel;
    public string Href { get; set; } = href;
    public string Method { get; set; } = method;
}
