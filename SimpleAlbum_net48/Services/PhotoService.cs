using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SimpleAlbum_net48.Helpers;
using SimpleAlbum_net48.Models;
using SimpleAlbum_net48.Repositories;

namespace SimpleAlbum_net48.Services
{
    public class PhotoService
    {

        PhotoRepository _repo;

        public PhotoService(string connString)
        {
            _repo = new PhotoRepository(connString);
        }

        public Result<List<GetPhotoContentDto>> GetAllPhotoContents()
        {
            try
            {
                var rawResult = new List<GetPhotoContentDto>();
                var resultFromRepo = _repo.GetAllBlob();
                foreach (var blob in resultFromRepo)
                {
                    rawResult.Add(new GetPhotoContentDto() { PhotoId = blob.PhotoId, Content = blob.Data });
                }
                return Result<List<GetPhotoContentDto>>.Success(rawResult);
            }
            catch (SqlException ex)
            {
                return Result<List<GetPhotoContentDto>>.Failure("Database error occurred while getting all photo contents.");
            }
            catch (Exception ex)
            {
                return Result<List<GetPhotoContentDto>>.Failure("An unexpected error occurred.");
            }
        }

        public Result<List<GetPhotoContentDto>> GetPhotoContentsByTag(string tag)
        {
            try
            {
                var rawResult = new List<GetPhotoContentDto>();
                var resultFromRepo = _repo.GetBlobByTag(tag);
                foreach (var blob in resultFromRepo)
                {
                    rawResult.Add(new GetPhotoContentDto() { PhotoId = blob.PhotoId, Content = blob.Data });
                }
                return Result<List<GetPhotoContentDto>>.Success(rawResult);
            }
            catch (SqlException ex)
            {
                return Result<List<GetPhotoContentDto>>.Failure("Database error occurred while getting photo contents by tag.");
            }
            catch (Exception ex)
            {
                return Result<List<GetPhotoContentDto>>.Failure("An unexpected error occurred.");
            }
        }

        public Result<GetFullPhotoDto> GetFullPhotoById(int id)
        {
            try
            {
                var info = _repo.GetMetadataById(id);
                var blob = _repo.GetBlobById(id);
                var rawResult = new GetFullPhotoDto() {
                    PhotoId = info.PhotoId,
                    PhotoName = info.PhotoName,
                    Tag = info.Tag,
                    Description = info.Description,
                    CreatedAt = info.CreatedAt,
                    UpdatedAt = info.UpdatedAt,
                    Content = blob.Data
                };
                return Result<GetFullPhotoDto>.Success(rawResult);
            }
            catch (SqlException ex)
            {
                return Result<GetFullPhotoDto>.Failure("Database error occurred while getting full photo.");
            }
            catch (Exception ex)
            {
                return Result<GetFullPhotoDto>.Failure("An unexpected error occurred.");
            }
        }

        public Result<SaveFileResult> Create(CreatePhotoDto dto)
        {
            try
            {
                // 資料轉換（DTO -> Entity）
                var newPhoto = new PhotoEntity
                {
                    PhotoName = string.IsNullOrWhiteSpace(dto.PhotoName)
                        ? $"Untitled_{DateTime.Now:yyyyMMdd_HHmmss}"
                        : dto.PhotoName,
                    Description = dto.Description,
                    Tag = dto.Tag,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                var newBlob = new PhotoBlobEntity
                {
                    Data = dto.Content
                };
                var cnecksum = HashHelper.ComputeSha256HexString(newBlob.Data);

                // NOTE: 故意保存中間結果，用於手工debug
                var resultFromRepo = _repo.Create(newPhoto, newBlob, cnecksum);

                // 封裝成功結果
                return Result<SaveFileResult>.Success(new SaveFileResult(resultFromRepo.Id, resultFromRepo.Checksum));
            }
            catch (ArgumentNullException ex)
            {
                // 針對已知的邏輯錯誤：例如 HashHelper 收到 null
                return Result<SaveFileResult>.Failure($"Invalid input: {ex.Message}");
            }
            // TODO: 以下兩段會大量重複，可考慮統一用泛化訊息
            catch (SqlException ex)
            {
                // 資料庫層錯誤：轉成友善錯誤（或記錄詳細例外後轉簡化訊息）
                return Result<SaveFileResult>.Failure("Database error occurred while creating photo.");
            }
            catch (Exception ex)
            {
                // 不明錯誤，回傳泛化訊息給上層
                // TODO: 假設有記錄系統，可做記錄 log，Logger.LogError(ex);
                return Result<SaveFileResult>.Failure("An unexpected error occurred.");
            }

        }

        public Result<List<GetPhotoNameDto>> GetAllPhotoName()
        {
            try
            {
                var rawResult = new List<GetPhotoNameDto>();
                var resultFromRepo = _repo.GetAllMetadata();
                foreach (var result in resultFromRepo)
                {
                    rawResult.Add(new GetPhotoNameDto() { PhotoId = result.PhotoId, PhotoName = result.PhotoName });
                }
                return Result<List<GetPhotoNameDto>>.Success(rawResult);
            }
            catch (SqlException ex)
            {
                return Result<List<GetPhotoNameDto>>.Failure("Database error occurred while getting all photo names.");
            }
            catch (Exception ex)
            {
                return Result<List<GetPhotoNameDto>>.Failure("An unexpected error occurred.");
            }
        }

        public Result<List<string>> GetDistinctTags()
        {
            try
            {
                var resultFromRepo = _repo.GetDistinctTags();
                return Result<List<string>>.Success(resultFromRepo);
            }
            catch (SqlException ex)
            {
                return Result<List<string>>.Failure("Database error occurred while getting distinct tags.");
            }
            catch (Exception ex)
            {
                return Result<List<string>>.Failure("An unexpected error occurred.");
            }
        }

        public Result<int> Update(UpdatePhotoDto dto)
        {
            try
            {
                var photo = new PhotoEntity
                {
                    PhotoId = dto.PhotoId,
                    PhotoName = string.IsNullOrWhiteSpace(dto.PhotoName)
                        ? $"Untitled_{DateTime.Now:yyyyMMdd_HHmmss}"
                        : dto.PhotoName,
                    Description = dto.Description,
                    Tag = dto.Tag,
                    UpdatedAt = DateTime.Now
                };

                var resultFromRepo = _repo.Update(photo);

                return Result<int>.Success(resultFromRepo);
            }
            catch (SqlException ex)
            {
                return Result<int>.Failure("Database error occurred while updating photo.");
            }
            catch (Exception ex)
            {
                return Result<int>.Failure("An unexpected error occurred.");
            }
        }

        public Result<int> DeleteById(int id)
        {
            try
            {
                var resultFromRepo = _repo.DeleteById(id);
                return Result<int>.Success(resultFromRepo);
            }
            catch (SqlException ex)
            {
                return Result<int>.Failure("Database error occurred while deleting by id.");
            }
            catch (Exception ex)
            {
                return Result<int>.Failure("An unexpected error occurred.");
            }
        } 
    }
}
