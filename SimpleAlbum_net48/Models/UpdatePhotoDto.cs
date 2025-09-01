using System;

namespace SimpleAlbum_net48.Models
{
    public class UpdatePhotoDto
    {
        public int PhotoId { get; set; }
        public string PhotoName { get; set; }
        public string Description { get; set; }
        public string Tag { get; set; }
    }
}