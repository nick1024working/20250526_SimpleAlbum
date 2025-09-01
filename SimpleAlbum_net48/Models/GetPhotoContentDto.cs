using System;

namespace SimpleAlbum_net48.Models
{
    public class GetPhotoContentDto
    {
        public int PhotoId { get; set; }
        public byte[] Content { get; set; } = Array.Empty<byte>();
    }
}