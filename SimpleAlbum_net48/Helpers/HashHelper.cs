using System;
using System.Text;

namespace SimpleAlbum_net48.Helpers
{
    public static class HashHelper
    {
        /// <summary>
        /// 把二進位陣列轉為十六進位字串 (小寫, x2 格式)
        /// 使用 StringBuilder 實現線性時間複雜度
        /// 目前為協助 大資源SHA256 驗證用途
        /// </summary>
        public static string ConvertToHexString(byte[] data)
        {
            // NOTE: 真的有錯後面還是會拋，但先拋能指定類型、省去執行邏輯、失敗更靠入口點。
            // 即 fail fast。
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (data.Length == 0)
                return string.Empty;

            var sb = new StringBuilder(data.Length * 2);
            foreach (var b in data)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }

        /// <summary>
        /// 計算輸入資料的 SHA256 雜湊值，並以十六進位字串格式回傳。
        /// </summary>
        public static string ComputeSha256HexString(byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var hashBytes = sha.ComputeHash(data);
                return HashHelper.ConvertToHexString(hashBytes);
            }
        }
    }
}
