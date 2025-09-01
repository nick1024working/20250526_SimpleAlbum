using SimpleAlbum_net48.Helpers;
using SimpleAlbum_net48.Models;
using SimpleAlbum_net48.Repositories;
using SimpleAlbum_net48.Services;
using SimpleAlbum_net48.Tests.Models;

namespace SimpleAlbum_net48.Tests;

[TestClass]
public class PhotoServiceTests
{
    private string _connStr = string.Empty;
    private List<CreatePhotoTestModel>? _testPhotos = null;

    [TestInitialize]
    public void Setup()
    {
        _connStr = "Data Source=localhost;Initial Catalog=SimpleAlbum;Integrated Security=True";
        _testPhotos = new List<CreatePhotoTestModel>();

        const int numbersOfTestPhotos = 10;

        for (int i = 1; i <= numbersOfTestPhotos; ++i)
        {
            var dto = new CreatePhotoDto
            {
                PhotoName = $"TestPhoto_{i}",
                Description = $"This is test photo {i}",
                Tag = $"Tag_{i % 3}",  // 製造重複 tag 測 distinct
                Content = System.Text.Encoding.UTF8.GetBytes($"Content_{i}")
            };


            var checksum = HashHelper.ComputeSha256HexString(dto.Content);

            _testPhotos.Add(new CreatePhotoTestModel(dto, checksum));
        }
    }

    [TestMethod]
    public void TestServiceCreation()
    {
        // Arrange
        var service = new PhotoService(_connStr);
        var testPhoto = _testPhotos[0];

        // Act
        var result = service.Create(testPhoto.Dto);

        // Assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsTrue(result.Value.Id > 0, "The new photo ID should be greater than zero.");
        Assert.AreEqual(result.Value.Checksum, testPhoto.Checksum);
    }

    [TestMethod]
    public void TestGetDistinctTags()
    {
        // Arrange
        var service = new PhotoService(_connStr);
        foreach (var fullPhoto in _testPhotos)
        {
            service.Create(fullPhoto.Dto);
        }

        // Act
        var result = service.GetDistinctTags();

        // Assert
        Assert.IsTrue(result.IsSuccess);
        var tagList = result.Value;

        // NOTE: 需要雙向等價
        foreach (var fullPhoto in _testPhotos)
        {
            Assert.IsTrue(tagList.Contains(fullPhoto.Dto.Tag));
        }
        foreach (var tag in tagList)
        {
            Assert.IsTrue(_testPhotos.Any(x => x.Dto.Tag == tag));
        }

        // NOTE: 更好的方法，先對原資料做DISTINCT
        var expectedTags = _testPhotos.Select(x => x.Dto.Tag).Distinct().ToList();
        CollectionAssert.AreEquivalent(expectedTags, tagList);
    }

    [TestMethod]
    public void TestGetAllAndDelete()
    {
        // Arrange
        var service = new PhotoService(_connStr);

        // Act
        var nowPhotos = service.GetAllPhotoName();

        // Assert
        foreach (var item in nowPhotos.Value)
        {
            var result = service.DeleteById(item.PhotoId);
            Assert.IsTrue(result.IsSuccess);
            Assert.IsTrue(result.Value == 1);
        }
    }
}
