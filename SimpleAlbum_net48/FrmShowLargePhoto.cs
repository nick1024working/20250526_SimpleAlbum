using System.Drawing;
using System.Windows.Forms;

namespace SimpleAlbum_net48
{
    public partial class FrmShowLargePhoto : Form
    {
        public FrmShowLargePhoto(Image image)
        {
            InitializeComponent();

            this.Text = "";
            pictureBox1.Image = image;
        }
    }
}
