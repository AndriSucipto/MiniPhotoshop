using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices; // Add this at the top of your file
using System.Drawing.Imaging;

namespace MiniPhotoshopGUI
{
    public partial class MainForm : Form
    {
        // Add these fields to fix CS0103
        private OpenFileDialog openFileDialog1 = new OpenFileDialog();
        private SaveFileDialog saveFileDialog1 = new SaveFileDialog();
        private Bitmap currentImage;
        private IntPtr nativeImage = IntPtr.Zero; // Move this inside the class

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void loadImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentImage = new Bitmap(openFileDialog1.FileName);
                    pictureBox1.Image = currentImage;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal membuka gambar:\n" + ex.Message);
                }
            }
        }

        private void saveImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Tidak ada gambar untuk disimpan.");
                return;
            }

            saveFileDialog1.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentImage.Save(saveFileDialog1.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menyimpan gambar:\n" + ex.Message);
                }
            }
        }

        // Greyscale conversion handler for menu item "greyscale"
        private void greyscaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Tidak ada gambar untuk dikonversi ke greyscale.");
                return;
            }

            // Ensure we have a writable Bitmap
            Bitmap src = pictureBox1.Image as Bitmap;
            Bitmap bmp = src != null ? new Bitmap(src) : new Bitmap(pictureBox1.Image);

            int w = bmp.Width;
            int h = bmp.Height;
            var rect = new Rectangle(0, 0, w, h);

            // Use LockBits + Marshal.Copy for reasonable performance
            var bmpData = bmp.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadWrite, bmp.PixelFormat);
            int bytesPerPixel = System.Drawing.Image.GetPixelFormatSize(bmp.PixelFormat) / 8;
            int stride = Math.Abs(bmpData.Stride);
            int length = stride * h;
            byte[] pixels = new byte[length];

            Marshal.Copy(bmpData.Scan0, pixels, 0, length);

            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idx = row + x * bytesPerPixel;
                    // Format expects B,G,R,(A)
                    byte b = pixels[idx + 0];
                    byte g = pixels[idx + 1];
                    byte r = pixels[idx + 2];

                    // Standard luminance formula
                    byte gray = (byte)(0.299 * r + 0.587 * g + 0.114 * b);

                    pixels[idx + 0] = gray;
                    pixels[idx + 1] = gray;
                    pixels[idx + 2] = gray;
                    // Preserve alpha if present
                }
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, length);
            bmp.UnlockBits(bmpData);

            // Update UI and currentImage reference
            pictureBox1.Image = bmp;
            currentImage = bmp;
        }

        // Negative conversion handler for menu item "Negative"
        private void negativeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Tidak ada gambar untuk dikonversi ke negative.");
                return;
            }

            // Ensure we have a writable Bitmap
            Bitmap src = pictureBox1.Image as Bitmap;
            Bitmap bmp = src != null ? new Bitmap(src) : new Bitmap(pictureBox1.Image);

            int w = bmp.Width;
            int h = bmp.Height;
            var rect = new Rectangle(0, 0, w, h);

            // Use LockBits + Marshal.Copy for performance
            var bmpData = bmp.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadWrite, bmp.PixelFormat);
            int bytesPerPixel = System.Drawing.Image.GetPixelFormatSize(bmp.PixelFormat) / 8;
            int stride = Math.Abs(bmpData.Stride);
            int length = stride * h;
            byte[] pixels = new byte[length];

            Marshal.Copy(bmpData.Scan0, pixels, 0, length);

            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int idx = row + x * bytesPerPixel;
                    // Format expects B,G,R,(A)
                    pixels[idx + 0] = (byte)(255 - pixels[idx + 0]); // B
                    pixels[idx + 1] = (byte)(255 - pixels[idx + 1]); // G
                    pixels[idx + 2] = (byte)(255 - pixels[idx + 2]); // R
                    // Preserve alpha if present (idx + 3)
                }
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, length);
            bmp.UnlockBits(bmpData);

            // Update UI and currentImage reference
            pictureBox1.Image = bmp;
            currentImage = bmp;
        }

        // Histogram display handler for menu item "Histogram"
        private void histogramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Tidak ada gambar untuk menampilkan histogram.");
                return;
            }

            // Read pixels from the displayed image (don't modify it)
            Bitmap src = pictureBox1.Image as Bitmap;
            Bitmap bmp = src != null ? new Bitmap(src) : new Bitmap(pictureBox1.Image);

            int w = bmp.Width;
            int h = bmp.Height;
            var rect = new Rectangle(0, 0, w, h);

            int[] histogram = new int[256];

            try
            {
                var data = bmp.LockBits(rect, ImageLockMode.ReadOnly, bmp.PixelFormat);
                int bpp = Image.GetPixelFormatSize(bmp.PixelFormat) / 8;
                int stride = Math.Abs(data.Stride);
                int length = stride * h;
                byte[] pixels = new byte[length];
                Marshal.Copy(data.Scan0, pixels, 0, length);

                if (bpp >= 3)
                {
                    for (int y = 0; y < h; y++)
                    {
                        int row = y * stride;
                        for (int x = 0; x < w; x++)
                        {
                            int idx = row + x * bpp;
                            byte B = pixels[idx + 0];
                            byte G = pixels[idx + 1];
                            byte R = pixels[idx + 2];
                            int gray = (int)(0.299 * R + 0.587 * G + 0.114 * B);
                            histogram[gray]++;
                        }
                    }
                }
                else
                {
                    // Fallback for indexed/unknown formats - use GetPixel (slower)
                    for (int y = 0; y < h; y++)
                    {
                        for (int x = 0; x < w; x++)
                        {
                            Color c = bmp.GetPixel(x, y);
                            int gray = (int)(0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
                            histogram[gray]++;
                        }
                    }
                }

                bmp.UnlockBits(data);
            }
            catch
            {
                // If LockBits fails, fallback to GetPixel
                Array.Clear(histogram, 0, histogram.Length);
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        Color c = bmp.GetPixel(x, y);
                        int gray = (int)(0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
                        histogram[gray]++;
                    }
                }
            }

            // Create histogram bitmap sized to the panel (histogramPictureBox fills panel1)
            int histW = Math.Max(256, panel1.ClientSize.Width);
            int histH = Math.Max(100, panel1.ClientSize.Height);
            Bitmap histBmp = new Bitmap(histW, histH);
            using (Graphics g = Graphics.FromImage(histBmp))
            {
                g.Clear(Color.Black);
                int max = 1;
                for (int i = 0; i < 256; i++)
                    if (histogram[i] > max) max = histogram[i];

                int barWidth = Math.Max(1, histW / 256);
                for (int i = 0; i < 256; i++)
                {
                    double ratio = (double)histogram[i] / max;
                    int barHeight = (int)(ratio * (histH - 4));
                    int x = i * barWidth;
                    int y = histH - barHeight;
                    // Draw grayscale bar
                    Color barColor = Color.FromArgb(i, i, i);
                    using (Brush b = new SolidBrush(barColor))
                    {
                        g.FillRectangle(b, x, y, barWidth, barHeight);
                    }
                }

                // Optional: draw border
                g.DrawRectangle(Pens.Gray, 0, 0, histW - 1, histH - 1);
            }

            // Show histogram in the right-side panel's PictureBox
            if (histogramPictureBox != null)
            {
                histogramPictureBox.Image?.Dispose();
                histogramPictureBox.Image = histBmp;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "PGM/PPM|*.pgm;*.ppm";

            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            // Free image lama
            if (nativeImage != IntPtr.Zero)
                MiniPhotoshopEngine.MP_FreeImage(nativeImage);

            // Load image dari DLL
            nativeImage = MiniPhotoshopEngine.MP_LoadImage(openFileDialog1.FileName);

            if (nativeImage == IntPtr.Zero)
            {
                MessageBox.Show("Gagal memuat gambar dari DLL.");
                return;
            }

            int w = MiniPhotoshopEngine.MP_GetWidth(nativeImage);
            int h = MiniPhotoshopEngine.MP_GetHeight(nativeImage);
            IntPtr buffer = MiniPhotoshopEngine.MP_GetBuffer(nativeImage);

            // Buat Bitmap kosong
            Bitmap bmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            // Copy buffer native → Bitmap C#
            var bmpData = bmp.LockBits(
                new Rectangle(0, 0, w, h),
                System.Drawing.Imaging.ImageLockMode.WriteOnly,
                bmp.PixelFormat);

            // Replace unsafe block with Marshal.Copy
            byte[] managedBuffer = new byte[w * h * 3];
            Marshal.Copy(buffer, managedBuffer, 0, managedBuffer.Length);
            Marshal.Copy(managedBuffer, 0, bmpData.Scan0, managedBuffer.Length);

            bmp.UnlockBits(bmpData);

            // Tampilkan
            pictureBox1.Image = bmp;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "PGM/PPM|*.pgm;*.ppm";

            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            // Free image lama
            if (nativeImage != IntPtr.Zero)
                MiniPhotoshopEngine.MP_FreeImage(nativeImage);

            // Load image dari DLL
            nativeImage = MiniPhotoshopEngine.MP_LoadImage(openFileDialog1.FileName);

            if (nativeImage == IntPtr.Zero)
            {
                MessageBox.Show("Gagal memuat gambar dari DLL.");
                return;
            }

            int w = MiniPhotoshopEngine.MP_GetWidth(nativeImage);
            int h = MiniPhotoshopEngine.MP_GetHeight(nativeImage);
            IntPtr buffer = MiniPhotoshopEngine.MP_GetBuffer(nativeImage);

            // Buat Bitmap kosong
            Bitmap bmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            // Copy buffer native → Bitmap C#
            var bmpData = bmp.LockBits(
                new Rectangle(0, 0, w, h),
                System.Drawing.Imaging.ImageLockMode.WriteOnly,
                bmp.PixelFormat);

            // Replace unsafe block with Marshal.Copy
            byte[] managedBuffer = new byte[w * h * 3];
            Marshal.Copy(buffer, managedBuffer, 0, managedBuffer.Length);
            Marshal.Copy(managedBuffer, 0, bmpData.Scan0, managedBuffer.Length);

            bmp.UnlockBits(bmpData);

            // Tampilkan
            pictureBox1.Image = bmp;
        }
    }
}
