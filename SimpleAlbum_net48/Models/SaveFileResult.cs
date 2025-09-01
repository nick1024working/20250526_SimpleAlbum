namespace SimpleAlbum_net48.Models
{
    public class SaveFileResult
    {
        public int Id { get; }
        public string Checksum { get; }

        public SaveFileResult(int id, string checksum)
        {
            Id = id;
            Checksum = checksum;
        }
    }
}