using SimpleAlbum_net48.Models;

namespace SimpleAlbum_net48.Tests.Models
{
    public class FullPhotoRepoModel
    {
        public PhotoEntity Photo { get; }
        public PhotoBlobEntity Blob { get; }
        public string Checksum { get; set; }

        public FullPhotoRepoModel(PhotoEntity photo, PhotoBlobEntity blob, string checksum)
        {
            Photo = photo;
            Blob = blob;
            Checksum = checksum;
        }
    }
}