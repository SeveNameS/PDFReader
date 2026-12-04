using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PDFtoImage;
using SkiaSharp;
using Tesseract;

namespace PDFReader
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void BrowseFolder(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                return;

            listFolder.Items.Clear();
            listFolder.DisplayMember = "Name";

            DirectoryInfo dir = new DirectoryInfo(folderPath);

            string filter = cbPDFOnly.Checked ? "*.pdf" : "*.*";

            FileInfo[] files = dir.GetFiles(filter);
            foreach (FileInfo file in files)
            {
                listFolder.Items.Add(file);
            }

            txtFolder.Text = folderPath;
            listFolder.Enabled = true;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbDialog = new FolderBrowserDialog())
            {
                DialogResult result = fbDialog.ShowDialog();
                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbDialog.SelectedPath))
                {
                    Properties.Settings.Default.folderPath = fbDialog.SelectedPath;
                    Properties.Settings.Default.Save();
                    BrowseFolder(fbDialog.SelectedPath);
                }
            }
        }

        private void cbPDFOnly_CheckedChanged(object sender, EventArgs e)
        {
            BrowseFolder(Properties.Settings.Default.folderPath);
        }

        private async void listFolder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listFolder.SelectedItem is FileInfo selectedFile)
            {
                await webView21.EnsureCoreWebView2Async();
                webView21.CoreWebView2.Navigate(new Uri(selectedFile.FullName).AbsoluteUri);
            }
        }

        private async void btnOCR_Click(object sender, EventArgs e)
        {
            if (!(listFolder.SelectedItem is FileInfo selectedFile))
            {
                MessageBox.Show("Please select a file first.");
                return;
            }

            btnOCR.Enabled = false;
            rtbOcrText.Text = "Running OCR, please wait...";

            try
            {
                string extractedText = await Task.Run(() =>
                {
                    StringBuilder sb = new StringBuilder();
                    using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default))
                    {
                        if (selectedFile.Extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                        {
                            using (var pdfStream = File.OpenRead(selectedFile.FullName))
                            {
                                // Convert each PDF page to an image and run OCR
                                foreach (SKBitmap bitmap in Conversion.ToImages(pdfStream))
                                {
                                    using (bitmap)
                                    using (SKData encoded = bitmap.Encode(SKEncodedImageFormat.Png, 100))
                                    using (var pix = Pix.LoadFromMemory(encoded.ToArray()))
                                    using (var page = engine.Process(pix))
                                    {
                                        sb.AppendLine(page.GetText());
                                    }
                                }
                            }
                        }
                        else
                        {
                            // Direct OCR for image files (.png, .jpg, .bmp, etc.)
                            using (var pix = Pix.LoadFromFile(selectedFile.FullName))
                            using (var page = engine.Process(pix))
                            {
                                sb.AppendLine(page.GetText());
                            }
                        }
                    }
                    return sb.ToString();
                });

                rtbOcrText.Text = extractedText;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"OCR Error: {ex.Message}");
            }
            finally
            {
                btnOCR.Enabled = true;
            }
        }
    }
}
