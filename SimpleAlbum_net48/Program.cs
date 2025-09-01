using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimpleAlbum_net48.Services;

// NOTE: 模擬依賴注入。

namespace SimpleAlbum_net48
{
    internal static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //// 判斷用哪個 connection string
            bool useLocalDB = true;
            string connectionName = useLocalDB ? "LocalDBConnection" : "LocalhostConnection";
            string connString = ConfigurationManager.ConnectionStrings[connectionName].ConnectionString;

            // 建立 Service
            var photoService = new PhotoService(connString);

            // 注入到 MainForm
            Application.Run(new FrmMain(photoService));
        }
    }
}
