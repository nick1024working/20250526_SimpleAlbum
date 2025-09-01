using System;

namespace SimpleAlbum_net48.Models
{
    public class PhotoBlobEntity
    {
        public int PhotoId { get; set; }
        public byte[] Data { get; set; } = Array.Empty<byte>();
    }
}