using SimpleAlbum_net48.Models;

namespace SimpleAlbum_net48.Tests.Models
{
    public class CreatePhotoTestModel
    {
        public CreatePhotoDto Dto { get; }
        public string Checksum { get; set; }

        public CreatePhotoTestModel(CreatePhotoDto dto, string checksum)
        {
            Dto = dto;
            Checksum = checksum;
        }
    }
}
