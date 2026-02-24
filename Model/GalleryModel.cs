namespace GalleryManager.Model;

public class GalleryModel
{
    private List<Artwork> artworks;
    private void GenerateArtworks()
    {
        for (int i = 0; i < 12; i++)
        {
            artworks.Add(new());
        }
    }
    public Artwork? GetArtwork(int i)
    {
        if (i > 0 && i < artworks.Count)
        {
            return artworks[i];
        }
        return null;
    }
    public List<Artwork> GetArtworks()
    {
        List<Artwork> outList = [];
        outList.AddRange(artworks);
        return outList;
    }
    public GalleryModel()
    {
        artworks = [];
        GenerateArtworks();
    }
}
