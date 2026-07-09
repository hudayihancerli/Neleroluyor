namespace NelerOluyor.Shared.Models;

public class LinkResource
{
    public string Rel { get; set; }
    public string Href { get; set; }
    public string Method { get; set; }

    public LinkResource(string rel, string href, string method)
    {
        Rel = rel;
        Href = href;
        Method = method;
    }
}
