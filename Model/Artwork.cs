using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace GalleryManager.Model;

public class Artwork : ObservableObject
{
    protected static readonly Random random = new();
    private static readonly string[] artworkAdjectives = ["Colorful", "Bright", "Dark", "Soft", "Bold", "Calm", "Warm", "Cool", "Simple", "Detailed"];
    private static readonly string[] artworkSubjects = ["Landscape", "Portrait", "Still Life", "Seascape", "Cityscape", "Forest Scene", "Mountain View", "Flower Garden", "Sunset Sky", "Abstract Shapes"];
    private readonly string _name;
    public string Name => _name;
    private readonly ArtworkType _type;
    public ArtworkType Type => _type;
    private readonly int _price;
    public int Price => _price;
    private readonly string _image;
    public string Image => _image;
    private bool _addable;
    public bool Addable
    {
        get => _addable;
        set { _addable = value; OnPropertyChanged(); }
    }
    private bool _removable;
    public bool Removable
    {
        get => _removable;
        set { _removable = value; OnPropertyChanged(); }
    }
    public RelayCommand AddCommand { get; set; }
    public RelayCommand RemoveCommand { get; set; }
    public Artwork()
    {
        _name = $"{artworkAdjectives[random.Next(artworkAdjectives.Length)]} {artworkSubjects[random.Next(artworkSubjects.Length)]}";
        _type = (ArtworkType)random.Next(0, 2);
        _price = random.Next(100, 2000);
        _image = $"assets/artwork{random.Next(0, 30)}.png";
        Addable = true;
        Removable = false;
    }
}

public enum ArtworkType
{
    Painting,
    Sculpture
}