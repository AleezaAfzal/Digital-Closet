namespace Vestaire.Models;

public static class WardrobeCategories
{
    public const string Top = "Top";
    public const string Bottom = "Bottom";
    public const string Dress = "Dress";
    public const string Blazer = "Blazer";
    public const string Coats = "Coats";
    public const string Shoes = "Shoes";
    public const string Accessories = "Accessories";

    public static readonly string[] All = { Top, Bottom, Dress, Blazer, Coats, Shoes, Accessories };

    public static readonly Dictionary<string, string[]> SubTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [Top] = new[] { "T-shirt", "Button-down", "Hoodie", "Tank top", "Sweater" },
        [Bottom] = new[] { "Jeans", "Trousers", "Cargo", "Shorts", "Skirt", "Sweatpants", "Chinos", "Leggings" },
        [Dress] = new[] { "Mini", "Midi", "Maxi", "Gown" },
        [Blazer] = new[] { "Slim-fit", "Oversized", "Tuxedo" },
        [Coats] = new[] { "Trench", "Puffer", "Wool Coat", "Parka", "Leather Jacket", "Pea Coat", "Raincoat" },
        [Shoes] = new[] { "Block Heels", "Sneakers", "Flats", "Loafers", "Boots", "Kitten Heels", "Sandals", "Flip Flop" },
        [Accessories] = new[] { "Earrings", "Glasses", "Necklace", "Belt", "Bandana", "Choker", "Bracelet", "Ring" }
    };
}
