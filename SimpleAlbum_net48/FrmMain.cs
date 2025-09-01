using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimpleAlbum_net48.Models;
using SimpleAlbum_net48.Properties;
using SimpleAlbum_net48.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace SimpleAlbum_net48
{
    public partial class FrmMain : Form
    {
        private PhotoService _photoService;
        private PhotoViewMode _currentMode;

        private enum PhotoViewMode
        {
            Create,
            Update
        }

        public FrmMain(PhotoService service)
        {
            _photoService = service;

            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = "SimpleAlbum";

            InitializeTabPage0();
            InitializeTabPage1();

            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
            listBoxP2.SelectedIndexChanged += ListBoxP2_SelectedIndexChanged;
            pictureBox1.DragEnter += PictureBox1_DragEnter;
            pictureBox1.DragDrop += PictureBox1_DragDrop;
        }

        private void InitializeTabPage0()
        {
            listBoxP1.Items.Clear();
            LoadAllTags(listBoxP1.Items);
            LoadAllPhotoContents(flowLayoutPanel1);
        }

        private void InitializeTabPage1()
        {
            listBoxP2.Items.Clear();
            listBoxP2.Items.Add("[+]新增照片");
            LoadAllNamesWithId(listBoxP2.Items);
            SwitchToLockMode();
        }



        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                InitializeTabPage0();
            }
            else if (tabControl1.SelectedIndex == 1)
            {
                InitializeTabPage1();
            }
        }


        private bool IsImageFile(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif";
        }

        private void PictureBox1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.All(f => IsImageFile(f)))
                    e.Effect = DragDropEffects.Copy;
                else
                    e.Effect = DragDropEffects.None;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void PictureBox1_DragDrop(object sender, DragEventArgs e)
        {
            // 我們只處理第一個檔案。
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
            {
                string file = files[0];
                if (file != null && IsImageFile(file))
                {
                    pictureBox1.Image = Image.FromFile(file);
                }
            }
        }

        private void ListBoxP2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxP2.SelectedIndex == -1)
            {
                SwitchToLockMode();
            }
            else if (listBoxP2.SelectedIndex == 0)
            {
                SwitchToCreateMode();
                _currentMode = PhotoViewMode.Create;
            }
            else
            {
                SwitchToUpdateMode();
                _currentMode = PhotoViewMode.Update;
            }
        }

        private void LoadAllTags(IList container)
        {
            var result = _photoService.GetDistinctTags();
            if (result.IsSuccess)
            {
                foreach (var tag in result.Value)
                {
                    container.Add(tag);
                }
            }
        }

        private void LoadAllNamesWithId(IList container)
        {
            var result = _photoService.GetAllPhotoName();
            if (result.IsSuccess)
            {
                foreach (var dto in result.Value)
                {
                    container.Add(new PhotoNameTagItem(dto.PhotoId, dto.PhotoName));
                }
            }
        }

        private void SwitchToLockMode()
        {
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            textBoxDesc.Enabled = false;
            pictureBox1.Enabled = false;
            button1.Enabled = false;
            button2.Enabled = false;
            pictureBox1.Enabled = false;

            textBox1.Text = "";
            textBox2.Text = "";
            textBoxDesc.Text = "";
            button1.Text = "";
            button2.Text = "";
            pictureBox1.Image = null;
            pictureBox1.BackgroundImage = null;
        }

        private void SwitchToCreateMode()
        {
            textBox1.Enabled = true;
            textBox2.Enabled = true;
            textBoxDesc.Enabled = true;
            pictureBox1.Enabled = true;
            button1.Enabled = true;
            button2.Enabled = false;
            pictureBox1.AllowDrop = true;

            textBox1.Text = "";
            textBox2.Text = "";
            textBoxDesc.Text = "";
            button1.Text = "新增";
            button2.Text = "刪除";

            pictureBox1.Image = null;
            pictureBox1.BackgroundImage = Properties.Resources.DragDropImage;
        }

        private void SwitchToUpdateMode()
        {
            textBox1.Enabled = true;
            textBox2.Enabled = true;
            textBoxDesc.Enabled = true;
            button1.Enabled = true;
            button2.Enabled = true;
            pictureBox1.Enabled = true;
            pictureBox1.AllowDrop = false;
            pictureBox1.BackgroundImage = null;

            var selectedItem = listBoxP2.SelectedItem as PhotoNameTagItem;
            var result = _photoService.GetFullPhotoById(selectedItem.PhotoId);
            if (result.IsSuccess)
            {
                textBox1.Text = result.Value.PhotoName;
                textBox2.Text = result.Value.Tag;
                textBoxDesc.Text = result.Value.Description;
                using (MemoryStream ms = new MemoryStream(result.Value.Content))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }
            }

            button1.Text = "存檔";
            button2.Text = "刪除";
        }


        private void LoadAllPhotoContents(FlowLayoutPanel flowLayoutPanel)
        {
            var result = _photoService.GetAllPhotoContents();
            if (result.IsSuccess)
            {
                LoadPhotoContentsByList(flowLayoutPanel, result.Value);
            }
        }

        private void LoadPhotoContentsByList(FlowLayoutPanel flowLayoutPanel, List<GetPhotoContentDto> contentList)
        {
            flowLayoutPanel.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel.WrapContents = true;
            flowLayoutPanel.AutoScroll = true;

            flowLayoutPanel.Controls.Clear();

            foreach (var blub in contentList)
            {
                PictureBox pic = new PictureBox();

                // 獨立 Bitmap，避免後續 Stream 鎖定問題
                using (MemoryStream ms = new MemoryStream(blub.Content))
                {
                    using (var tempImage = Image.FromStream(ms))
                    {
                        pic.Image = new Bitmap(tempImage);
                    }
                }

                pic.Tag = blub.PhotoId;

                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.Width = 225;
                pic.Height = 150;

                pic.Click += PictureBox_Click;

                flowLayoutPanel.Controls.Add(pic);
            }
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            var pictureBox = sender as PictureBox;
            if (pictureBox == null || pictureBox.Image == null)
                return;

            var largeForm = new FrmShowLargePhoto(pictureBox.Image);
            largeForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_currentMode == PhotoViewMode.Create)
            {
                CreateNewPhoto();
            }
            else if (_currentMode == PhotoViewMode.Update)
            {
                UpdateExistingPhoto();
            }
        }

        private void CreateNewPhoto()
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("請先拖入照片！");
                return;
            }

            byte[] content = null;
            using (MemoryStream ms = new MemoryStream())
            {
                pictureBox1.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                content = ms.ToArray();
            }

            var dto = new CreatePhotoDto()
            {
                PhotoName = textBox1.Text,
                Tag = textBox2.Text,
                Description = textBoxDesc.Text,
                Content = content
            };

            _photoService.Create(dto);

            MessageBox.Show("新增照片成功！");

            InitializeTabPage1();
        }
        private void UpdateExistingPhoto()
        {

            var selectedItem = listBoxP2.SelectedItem as PhotoNameTagItem;
            if (selectedItem == null)
            {
                return;
            }

            var dto = new UpdatePhotoDto()
            {
                PhotoId = selectedItem.PhotoId,
                PhotoName = textBox1.Text,
                Tag = textBox2.Text,
                Description = textBoxDesc.Text,
            };

            _photoService.Update(dto);

            MessageBox.Show("更新照片成功！");

            InitializeTabPage1();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var selectedItem = listBoxP2.SelectedItem as PhotoNameTagItem;
            if (selectedItem == null)
            {
                return;
            }

            _photoService.DeleteById(selectedItem.PhotoId);

            MessageBox.Show("刪除照片成功！");

            // 重新載入 ListBox 資料
            listBoxP2.Items.Clear();
            listBoxP2.Items.Add("[+]新增照片");
            LoadAllNamesWithId(listBoxP2.Items);

            InitializeTabPage1();
        }

        private void listBoxP1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxP1.SelectedItem  == null)
            {
                return;
            }
            var tag = listBoxP1.SelectedItem.ToString();
            var result = _photoService.GetPhotoContentsByTag(tag);
            if (result.IsSuccess)
            {
                LoadPhotoContentsByList(flowLayoutPanel1, result.Value);
            }
        }
    }
}
