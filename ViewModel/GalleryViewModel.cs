using GalleryManager.Model;
using System.Collections.ObjectModel;

namespace GalleryManager.ViewModel;

public class GalleryViewModel : ViewModelBase
{
    private readonly GalleryModel _galleryModel;
    public ObservableCollection<Artwork> AllArtworks => [.. _galleryModel.GetArtworks()];
    public ObservableCollection<Artwork> SelectedArtworks { get; set; } = [];
    public Artwork? Artwork0 => SelectedArtworks.Count > 0 ? SelectedArtworks[0] : null;
    public Artwork? Artwork1 => SelectedArtworks.Count > 1 ? SelectedArtworks[1] : null;
    public Artwork? Artwork2 => SelectedArtworks.Count > 2 ? SelectedArtworks[2] : null;
    public Artwork? Artwork3 => SelectedArtworks.Count > 3 ? SelectedArtworks[3] : null;
    public Artwork? Artwork4 => SelectedArtworks.Count > 4 ? SelectedArtworks[4] : null;
    public Artwork? Artwork5 => SelectedArtworks.Count > 5 ? SelectedArtworks[5] : null;
    private void UpdateDisplay()
    {
        OnPropertyChanged(nameof(Artwork0));
        OnPropertyChanged(nameof(Artwork1));
        OnPropertyChanged(nameof(Artwork2));
        OnPropertyChanged(nameof(Artwork3));
        OnPropertyChanged(nameof(Artwork4));
        OnPropertyChanged(nameof(Artwork5));
    }
    private void UpdateAllArtworks()
    {
        foreach (Artwork artwork in _galleryModel.GetArtworks())
        {
            artwork.AddCommand = new(() =>
            {
                if (SelectedArtworks.Count < 6)
                {
                    SelectedArtworks.Add(artwork);
                    artwork.Addable = false;
                    artwork.Removable = true;
                    UpdateDisplay();
                }
            });
            artwork.RemoveCommand = new(() =>
            {
                if (SelectedArtworks.Contains(artwork))
                {
                    SelectedArtworks.Remove(artwork);
                    artwork.Addable = true;
                    artwork.Removable = false;
                    UpdateDisplay();
                }
            });
        }
    }
    public GalleryViewModel(GalleryModel model)
    {
        _galleryModel = model;
        UpdateAllArtworks();
    }
}
