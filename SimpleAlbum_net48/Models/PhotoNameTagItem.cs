namespace SimpleAlbum_net48.Models
{
    public class PhotoNameTagItem
    {
        public int PhotoId { get; }
        public string PhotoName { get; }

        public PhotoNameTagItem(int id, string name)
        {
            PhotoId = id;
            PhotoName = name;
        }

        public override string ToString()
        {
            return PhotoName;
        }
    }
}
