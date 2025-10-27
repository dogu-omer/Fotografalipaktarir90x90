using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace FotoToExcel90x90
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnSelectFolder_Click(object? sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                txtFolder.Text = fbd.SelectedPath;
            }
        }

        private void btnRun_Click(object? sender, EventArgs e)
        {
            var folder = txtFolder.Text;
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
            {
                MessageBox.Show("Geçerli bir klasör seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int targetPx = (int)nudSize.Value;
            try
            {
                string outPath = Path.Combine(folder, "FotografRaporu.xlsx");
                CreateExcelWithImages(folder, outPath, targetPx);
                MessageBox.Show($"Tamamlandı.\n{outPath}", "Bitti", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void CreateExcelWithImages(string imageFolder, string outputPath, int targetPx)
        {
            var patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.bmp", "*.gif" };
            var files = patterns.SelectMany(p => Directory.GetFiles(imageFolder, p, SearchOption.TopDirectoryOnly))
                                .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
                                .ToList();

            if (files.Count == 0)
                throw new InvalidOperationException("Klasörde uygun resim bulunamadı.");

            using var wb = new XSSFWorkbook();
            var sheet = wb.CreateSheet("Rapor");

            int colB = 1;
            int widthUnits = PixelsToColumnWidth(targetPx);
            sheet.SetColumnWidth(colB, widthUnits);

            int rowStart = 3; // B4

            var drawing = sheet.CreateDrawingPatriarch();

            for (int i = 0; i < files.Count; i++)
            {
                int rowIndex = rowStart + i;
                var row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
                row.HeightInPoints = PixelsToPoints(targetPx);

                byte[] resized = ResizeToSquare(files[i], targetPx);

                int picType = GetPictureTypeByExt(files[i]);
                int picIdx = wb.AddPicture(resized, picType);

                var anchor = wb.GetCreationHelper().CreateClientAnchor();
                anchor.Col1 = colB;
                anchor.Row1 = rowIndex;
                anchor.Col2 = colB + 1;
                anchor.Row2 = rowIndex + 1;
                anchor.AnchorType = NPOI.SS.UserModel.AnchorType.MoveDontResize;

                var picture = drawing.CreatePicture(anchor, picIdx);
                picture.Resize(1.0);
            }

            var title = sheet.GetRow(0) ?? sheet.CreateRow(0);
            var cell = title.GetCell(1) ?? title.CreateCell(1);
            cell.SetCellValue("Fotoğraf Raporu (B4'ten aşağı)");

            using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            wb.Write(fs);
        }

        private static byte[] ResizeToSquare(string path, int targetPx)
        {
            using var src = (System.Drawing.Image)System.Drawing.Image.FromFile(path);
            using var bmp = new Bitmap(targetPx, targetPx);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

                float ratio = Math.Min((float)targetPx / src.Width, (float)targetPx / src.Height);
                int w = (int)(src.Width * ratio);
                int h = (int)(src.Height * ratio);
                int x = (targetPx - w) / 2;
                int y = (targetPx - h) / 2;
                var fitRect = new Rectangle(x, y, w, h);

                g.Clear(Color.White);
                g.DrawImage(src, fitRect);
            }

            using var ms = new MemoryStream();
            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }

        private static int GetPictureTypeByExt(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            return ext switch
            {
                ".jpg" or ".jpeg" => (int)NPOI.SS.UserModel.PictureType.JPEG,
                ".png"            => (int)NPOI.SS.UserModel.PictureType.PNG,
                ".bmp"            => (int)NPOI.SS.UserModel.PictureType.PNG,
                ".gif"            => (int)NPOI.SS.UserModel.PictureType.PNG,
                _                 => (int)NPOI.SS.UserModel.PictureType.PNG
            };
        }

        private static int PixelsToColumnWidth(int pixels)
        {
            double widthChars = (pixels - 5.0) / 7.0;
            return (int)Math.Round(widthChars * 256, MidpointRounding.AwayFromZero);
        }

        private static float PixelsToPoints(int pixels, float dpi = 96f)
        {
            return pixels * 72f / dpi;
        }
    }
}
