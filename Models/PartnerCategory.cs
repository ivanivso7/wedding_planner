
namespace Vjezbe2.Models;

public class PartnerCategory
{
    public int Id { get; set; }

    public string Name { get; set; }
        = string.Empty;

    public string? Description
    { get; set; }

    // Navigation property
    public ICollection<Partner>
        Partners
    { get; set; }
        = new List<Partner>();
}
