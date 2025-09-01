using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SimpleAlbum_net48;
using SimpleAlbum_net48.Helpers;
using SimpleAlbum_net48.Models;
using SimpleAlbum_net48.Repositories;
using SimpleAlbum_net48.Tests.Models;

namespace SimpleAlbum_net48.Tests
{
    [TestClass]
    public class PhotoRepositoryTests
    {
        private string _connStr = string.Empty;
        private List<FullPhotoRepoModel>? _testPhotos = null;

        [TestInitialize]
        public void Setup()
        {
            _connStr = "Data Source=localhost;Initial Catalog=SimpleAlbum;Integrated Security=True";
            _testPhotos = new List<FullPhotoRepoModel>();

            const int numbersOfTestPhotos = 10;

            for (int i = 1; i <= numbersOfTestPhotos; ++i)
            {
                var photo = new PhotoEntity
                {
                    PhotoName = $"TestPhoto_{i}",
                    Description = $"This is test photo {i}",
                    Tag = $"Tag_{i % 3}",  // 製造重複 tag 測 distinct
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                var blobData = System.Text.Encoding.UTF8.GetBytes($"Content_{i}");
                var blob = new PhotoBlobEntity { Data = blobData };

                var checksum = HashHelper.ComputeSha256HexString(blobData);

                _testPhotos.Add(new FullPhotoRepoModel(photo, blob, checksum));
            }
        }

        [TestMethod]
        public void TestFast()
        {
            // Arrange
            var repo = new PhotoRepository(_connStr);

            // Act
            var result = repo.GetAllMetadata();

            // Assert
            foreach (var item in result)
            {
                Assert.IsTrue(item.PhotoId > 0, "The new photo ID should be greater than zero.");
            }
        }

        [TestMethod]
        public void TestRepositoryCreation()
        {
            // Arrange
            var repo = new PhotoRepository(_connStr);

            var testPhoto = _testPhotos[0];

            // Act
            var result = repo.Create(testPhoto.Photo, testPhoto.Blob, testPhoto.Checksum);

            // Assert
            Assert.IsTrue(result.Id > 0, "The new photo ID should be greater than zero.");
            Assert.AreEqual(testPhoto.Checksum, result.Checksum);
        }

        [TestMethod]
        public void InsertMultiplePhotosAndVerify()
        {
            var repo = new PhotoRepository(_connStr);
            var createdIds = new List<int>();

            try
            {
                // Insert multiple
                foreach (var fullPhoto in _testPhotos)
                {
                    var result = repo.Create(fullPhoto.Photo, fullPhoto.Blob, fullPhoto.Checksum);
                    Assert.IsTrue(result.Id > 0);
                    Assert.AreEqual(result.Checksum, fullPhoto.Checksum);
                    createdIds.Add(result.Id);
                }

                // Verify retrieval
                foreach (var id in createdIds)
                {
                    var fetched = repo.GetMetadataById(id);
                    Assert.IsNotNull(fetched);
                    Assert.IsTrue(fetched.PhotoName.StartsWith("TestPhoto_"));
                }
            }
            finally
            {
                // Clean up
                foreach (var id in createdIds)
                {
                    repo.DeleteById(id);
                }
            }
        }



        [TestMethod]
        public void InsertMultiplePhotosAndGet()
        {
            var repo = new PhotoRepository(_connStr);
            var createdIds = new List<int>();

            try
            {
                // Insert multiple
                foreach (var fullPhoto in _testPhotos)
                {
                    var result = repo.Create(fullPhoto.Photo, fullPhoto.Blob, fullPhoto.Checksum);
                    Assert.IsTrue(result.Id > 0);
                    Assert.AreEqual(result.Checksum, fullPhoto.Checksum);
                    createdIds.Add(result.Id);
                }

                // Verify GetAllBlob
                foreach (var fetchedAll in repo.GetAllBlob())
                {
                    Assert.IsTrue(_testPhotos.Any(x => x.Blob.Data.SequenceEqual(fetchedAll.Data)));
                }

                // Verify GetBlobByName
                foreach (var fullPhoto in _testPhotos)
                {
                    var fetchedByName = repo.GetBlobByName(fullPhoto.Photo.PhotoName);
                    Assert.IsTrue(fetchedByName.Any(x => x.Data.SequenceEqual(fullPhoto.Blob.Data)));
                }

                // Verify GetBlobByTag
                foreach (var fullPhoto in _testPhotos)
                {
                    var fetchedByTag = repo.GetBlobByTag(fullPhoto.Photo.Tag);
                    Assert.IsTrue(fetchedByTag.Any(x => x.Data.SequenceEqual(fullPhoto.Blob.Data)));
                }

                // Verify GetDistinctTags
                var fetchedList = repo.GetDistinctTags();
                foreach (var fullPhoto in _testPhotos)
                {
                    Assert.IsTrue(fetchedList.Contains(fullPhoto.Photo.Tag));
                }
            }
            finally
            {
                // Clean up
                foreach (var id in createdIds)
                {
                    repo.DeleteById(id);
                }
            }
        }

    }
}