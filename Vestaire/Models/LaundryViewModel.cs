namespace Vestaire.Models;

public class LaundryViewModel
{
    public List<WardrobeItem> InLaundry { get; set; } = new();
    public List<WardrobeItem> Available { get; set; } = new();
}
