using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SimpleAlbum_net48.Helpers;
using SimpleAlbum_net48.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SimpleAlbum_net48.Repositories
{
    public class PhotoRepository
    {
        private string _connString;
        
        public PhotoRepository(string connString)
        {
            _connString = connString;
        }

        private byte[] GetBlobChecksum(SqlConnection conn, SqlTransaction tran, int id)
        {
            var cmd = new SqlCommand("uspGetPhotoBlobChecksum", conn, tran) { CommandType = CommandType.StoredProcedure};
            cmd.Parameters.Add("@PhotoId", SqlDbType.Int).Value = id;

            var outParam = new SqlParameter("@Checksum", SqlDbType.VarBinary, 32){ Direction = ParameterDirection.Output };
            cmd.Parameters.Add(outParam);

            cmd.ExecuteNonQuery();

            return (byte[])outParam.Value;
        } 

        private List<PhotoBlobEntity> GetBlobListByCommandHelper(SqlCommand cmd)
        {
            var result = new List<PhotoBlobEntity>();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new PhotoBlobEntity() { PhotoId = (int)reader["PhotoId"], Data = (byte[])reader["Data"] });
            }
            return result;
        }

        public List<PhotoBlobEntity> GetAllBlob()
        {
            
            string sqlString = @"SELECT * FROM PhotoBlobs";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(sqlString, conn))
            {
                conn.Open();
                return GetBlobListByCommandHelper(cmd);
            }
        }

        public PhotoBlobEntity GetBlobById(int id)
        {
            string sqlString = @"
                SELECT b.PhotoId, b.Data
                FROM PhotoBlobs AS b
                WHERE b.PhotoId = @PhotoId";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(sqlString, conn))
            {
                cmd.Parameters.Add("@PhotoId", SqlDbType.Int).Value = id;
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new PhotoBlobEntity() { PhotoId = (int)reader["PhotoId"], Data = (byte[])reader["Data"] };
                }
                else
                {
                    throw new Exception($"Photo with ID {id} not found.");
                }
            }
        }

        public List<PhotoBlobEntity> GetBlobByName(string name)
        {
            string sqlString = @"
                SELECT b.PhotoId, b.Data
                FROM PhotoBlobs AS b
                JOIN Photos AS p
                    ON b.PhotoId = p.PhotoId
                WHERE p.PhotoName = @PhotoName";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(sqlString, conn))
            {
                cmd.Parameters.Add("@PhotoName", SqlDbType.NVarChar, 255).Value = name;
                conn.Open();
                return GetBlobListByCommandHelper(cmd);
            }
        }

        /// <summary>
        /// 根據指定的 Tag 查詢並取得對應的照片檔案二進位資料 (PhotoBlob) 清單。
        /// </summary>
        public List<PhotoBlobEntity> GetBlobByTag(string Tag)
        {
            string sqlString = @"
                SELECT b.PhotoId, b.Data
                FROM PhotoBlobs AS b
                JOIN Photos AS p
                    ON b.PhotoId = p.PhotoId
                WHERE p.Tag = @Tag";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(sqlString, conn))
            {
                cmd.Parameters.Add("@Tag", SqlDbType.NVarChar, 50).Value = Tag;
                conn.Open();
                return GetBlobListByCommandHelper(cmd);
            }
        }

        public List<PhotoEntity> GetAllMetadata()
        {
            var result = new List<PhotoEntity>();
            string sqlString = @"SELECT * FROM Photos";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(sqlString, conn))
            {
                conn.Open();

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new PhotoEntity()
                    {
                        PhotoId = (int)reader["PhotoId"],
                        PhotoName = reader["PhotoName"] == DBNull.Value ? "" : (string)reader["PhotoName"],
                        Description = reader["Description"] == DBNull.Value ? "" : (string)reader["Description"],
                        Tag = reader["Tag"] == DBNull.Value ? "" : (string)reader["Tag"],
                        CreatedAt = (DateTime)reader["CreatedAt"],
                        UpdatedAt = (DateTime)reader["UpdatedAt"]
                    });
                }
                return result;
            }
        }

        /// <summary>
        /// 根據指定的 PhotoId 查詢並取得該照片的文字中繼資料 (Metadata)，包含名稱、描述、標籤與時間資訊。
        /// </summary>
        /// <exception cref="Exception">當查無照片時拋出</exception>
        public PhotoEntity GetMetadataById(int id)
        {
            string sqlString = @"SELECT * FROM Photos WHERE PhotoId = @PhotoId";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(sqlString, conn))
            {
                cmd.Parameters.Add("@PhotoId", SqlDbType.Int).Value = id;
                conn.Open();

                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new PhotoEntity()
                    {
                        // Notice that 在DB中，PhotoId, PhotoName, CreatedAt, UpdatedAt 為 NOT NULL
                        PhotoId = (int)reader["PhotoId"],
                        PhotoName = reader["PhotoName"] == DBNull.Value ? "" : (string)reader["PhotoName"],
                        Description = reader["Description"] == DBNull.Value ? "" : (string)reader["Description"],
                        Tag = reader["Tag"] == DBNull.Value ? "" : (string)reader["Tag"],
                        CreatedAt = (DateTime)reader["CreatedAt"],
                        UpdatedAt = (DateTime)reader["UpdatedAt"]
                    };
                }
                else
                {
                    throw new Exception($"Photo with ID {id} not found.");
                }
            }
        }

        private int InsertPhoto(SqlConnection conn, SqlTransaction tran, PhotoEntity photo)
        {
            string sqlString = @"
                            INSERT INTO [dbo].[Photos] (
                                [PhotoName],
                                [Description],
                                [Tag],
                                [CreatedAt],
                                [UpdatedAt]
                            )
                            VALUES (
                                @PhotoName,
                                @Description,
                                @Tag,
                                @CreatedAt,
                                @UpdatedAt);
                            SELECT SCOPE_IDENTITY()";
            using (var cmd = new SqlCommand(sqlString, conn, tran))
            {
                cmd.Parameters.Add("@PhotoName", SqlDbType.NVarChar, 255).Value = photo.PhotoName;
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = photo.Description;
                cmd.Parameters.Add("@Tag", SqlDbType.NVarChar, 50).Value = photo.Tag;
                cmd.Parameters.Add("@CreatedAt", SqlDbType.DateTime).Value = photo.CreatedAt;
                cmd.Parameters.Add("@UpdatedAt", SqlDbType.DateTime).Value = photo.UpdatedAt;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void InsertBlob(SqlConnection conn, SqlTransaction tran, PhotoBlobEntity blub)
        {
            string sqlString = @"INSERT INTO [dbo].[PhotoBlobs] (
                                [PhotoId],
                                [Data]
                            )
                            VALUES (
                                @Id,
                                @Data)";
            using (var cmd = new SqlCommand(sqlString, conn, tran))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = blub.PhotoId;
                cmd.Parameters.Add("@Data", SqlDbType.VarBinary).Value = blub.Data;
                cmd.ExecuteNonQuery();
            }
        }

        public SaveFileResult Create(PhotoEntity photo, PhotoBlobEntity blub, string expectedCheckSumHex)
        {
            using (var conn = new SqlConnection(_connString))
            {
                conn.Open();

                // 三個查詢要一起做
                // 1. 插入資料至主表[dbo].[Photos]
                // 2. 插入資料至[dbo].[PhotoBlobs]
                // 3. 執行[dbo].[uspGetPhotoBlobChecksum]
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int newId = blub.PhotoId = InsertPhoto(conn, tran, photo);
                        InsertBlob(conn, tran, blub);
                        string actualChecksumHex = HashHelper.ConvertToHexString(GetBlobChecksum(conn, tran, newId));

                        if (!expectedCheckSumHex.Equals(actualChecksumHex, StringComparison.OrdinalIgnoreCase)) {
                            throw new Exception("Checksum mismatch: content corrupted.");
                        }

                        tran.Commit();
                        return new SaveFileResult(newId, actualChecksumHex);
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public int Update(PhotoEntity photo)
        {
            string sqlString = @"
                Update [dbo].[Photos]
                SET [PhotoName] = @PhotoName,
                    [Description] = @Description,
                    [Tag] = @Tag,
                    [UpdatedAt] = @UpdatedAt
                WHERE PhotoId = @PhotoId";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(sqlString, conn))
            {
                cmd.Parameters.Add("@PhotoId", SqlDbType.Int).Value = photo.PhotoId;
                cmd.Parameters.Add("@PhotoName", SqlDbType.NVarChar, 255).Value = photo.PhotoName;
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = photo.Description;
                cmd.Parameters.Add("@Tag", SqlDbType.NVarChar, 50).Value = photo.Tag;
                cmd.Parameters.Add("@UpdatedAt", SqlDbType.DateTime).Value = photo.UpdatedAt;
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public List<string> GetDistinctTags()
        {
            var result = new List<string>();
            string sqlString = @"SELECT DISTINCT Tag FROM Photos";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(sqlString, conn))
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(reader["Tag"] == DBNull.Value ? "" : (string)reader["Tag"]);
                    // 資料庫欄位若為 nvarchar、varchar、text 可選以下方式
                    // result.Add(reader["Tag"] as string ?? "");
                }
            }
            return result;
        }

        public int DeleteById(int id)
        {
            string sqlString = @"
                DELETE [dbo].[Photos]
                WHERE PhotoId = @PhotoId";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(sqlString, conn))
            {
                cmd.Parameters.Add("@PhotoId", SqlDbType.Int).Value = id;
                conn.Open();

                return cmd.ExecuteNonQuery();
            }
        }
    }
}
