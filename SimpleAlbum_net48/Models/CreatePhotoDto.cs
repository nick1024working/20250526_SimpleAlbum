using System;

namespace SimpleAlbum_net48.Models
{
    public class CreatePhotoDto
    {
        public string PhotoName { get; set; }
        public string Description { get; set; }
        public string Tag { get; set; }
        public byte[] Content { get; set; } = Array.Empty<byte>();
    }
}