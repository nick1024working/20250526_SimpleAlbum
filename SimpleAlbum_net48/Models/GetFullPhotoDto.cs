using System;

namespace SimpleAlbum_net48.Models
{
    public class GetFullPhotoDto
    {
        public int PhotoId { get; set; }
        public string PhotoName { get; set; }
        public string Description { get; set; }
        public string Tag { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public byte[] Content { get; set; } = Array.Empty<byte>();
    }
}