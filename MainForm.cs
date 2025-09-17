using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ColoringAppFixed
{
    public partial class MainForm : Form
    {
        private Bitmap currentBitmap;
        private Color selectedColor = Color.Red;
        private PrintDocument printDoc;

        public MainForm()
        {
            InitializeComponent();
            printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Load and convert to 32bppArgb for LockBits manipulations
                    using (var tmp = new Bitmap(ofd.FileName))
                    {
                        currentBitmap = new Bitmap(tmp.Width, tmp.Height, PixelFormat.Format32bppArgb);
                        using (Graphics g = Graphics.FromImage(currentBitmap))
                        {
                            g.Clear(Color.Transparent);
                            g.DrawImage(tmp, 0, 0, tmp.Width, tmp.Height);
                        }
                    }
                    pictureBox1.Image = currentBitmap;
                    lblMessage.Text = Path.GetFileName(ofd.FileName) + " загружено.";
                }
            }
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (currentBitmap == null) return;

            Point imgPt = TranslateZoomMousePosition(pictureBox1, e);
            if (imgPt.X < 0 || imgPt.Y < 0) return;

            // Perform flood fill at imgPt
            FloodFillLockBits(currentBitmap, imgPt.X, imgPt.Y, selectedColor);
            pictureBox1.Invalidate();
            lblMessage.Text = "Область закрашена.";
        }

        // Translate mouse coords to image coords when PictureBox.SizeMode = Zoom
        private Point TranslateZoomMousePosition(PictureBox pb, MouseEventArgs e)
        {
            if (pb.Image == null) return new Point(-1, -1);

            var img = pb.Image;
            int imgX = e.X, imgY = e.Y;

            if (pb.SizeMode == PictureBoxSizeMode.Normal || pb.SizeMode == PictureBoxSizeMode.AutoSize)
            {
                return new Point(imgX, imgY);
            }
            else if (pb.SizeMode == PictureBoxSizeMode.StretchImage)
            {
                float xScale = (float)img.Width / pb.Width;
                float yScale = (float)img.Height / pb.Height;
                return new Point((int)(e.X * xScale), (int)(e.Y * yScale));
            }
            else if (pb.SizeMode == PictureBoxSizeMode.Zoom)
            {
                float imageRatio = (float)img.Width / img.Height;
                float boxRatio = (float)pb.Width / pb.Height;
                int drawWidth, drawHeight, offsetX, offsetY;
                if (imageRatio > boxRatio)
                {
                    drawWidth = pb.Width;
                    drawHeight = (int)(pb.Width / imageRatio);
                    offsetX = 0;
                    offsetY = (pb.Height - drawHeight) / 2;
                }
                else
                {
                    drawHeight = pb.Height;
                    drawWidth = (int)(pb.Height * imageRatio);
                    offsetY = 0;
                    offsetX = (pb.Width - drawWidth) / 2;
                }

                if (e.X < offsetX || e.X >= offsetX + drawWidth || e.Y < offsetY || e.Y >= offsetY + drawHeight)
                    return new Point(-1, -1);

                int px = (int)((e.X - offsetX) * (img.Width / (float)drawWidth));
                int py = (int)((e.Y - offsetY) * (img.Height / (float)drawHeight));
                return new Point(px, py);
            }
            return new Point(-1, -1);
        }

        private void FloodFillLockBits(Bitmap bmp, int startX, int startY, Color fillColor)
        {
            int width = bmp.Width;
            int height = bmp.Height;

            if (startX < 0 || startX >= width || startY < 0 || startY >= height) return;

            BitmapData data = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            int stride = data.Stride;
            int bytes = Math.Abs(stride) * height;
            byte[] buffer = new byte[bytes];
            Marshal.Copy(data.Scan0, buffer, 0, bytes);

            int idx0 = startY * stride + startX * 4;
            if (idx0 < 0 || idx0 + 3 >= bytes)
            {
                bmp.UnlockBits(data);
                return;
            }

            // get target color (ARGB)
            int tb = buffer[idx0];
            int tg = buffer[idx0 + 1];
            int tr = buffer[idx0 + 2];
            int ta = buffer[idx0 + 3];
            int targetArgb = (ta << 24) | (tr << 16) | (tg << 8) | tb;

            int replacementArgb = (fillColor.A << 24) | (fillColor.R << 16) | (fillColor.G << 8) | fillColor.B;
            if (targetArgb == replacementArgb)
            {
                bmp.UnlockBits(data);
                return;
            }

            var stack = new Stack<Point>();
            stack.Push(new Point(startX, startY));

            while (stack.Count > 0)
            {
                var p = stack.Pop();
                int x = p.X;
                int y = p.Y;
                if (x < 0 || x >= width || y < 0 || y >= height) continue;

                int index = y * stride + x * 4;
                if (index < 0 || index + 3 >= bytes) continue;

                int cb = buffer[index];
                int cg = buffer[index + 1];
                int cr = buffer[index + 2];
                int ca = buffer[index + 3];
                int curArgb = (ca << 24) | (cr << 16) | (cg << 8) | cb;
                if (curArgb != targetArgb) continue;

                // set pixel to replacement
                buffer[index] = (byte)(replacementArgb & 0xFF); // B
                buffer[index + 1] = (byte)((replacementArgb >> 8) & 0xFF); // G
                buffer[index + 2] = (byte)((replacementArgb >> 16) & 0xFF); // R
                buffer[index + 3] = (byte)((replacementArgb >> 24) & 0xFF); // A

                // push neighbors
                stack.Push(new Point(x + 1, y));
                stack.Push(new Point(x - 1, y));
                stack.Push(new Point(x, y + 1));
                stack.Push(new Point(x, y - 1));
            }

            // copy back
            Marshal.Copy(buffer, 0, data.Scan0, bytes);
            bmp.UnlockBits(data);
        }

        private void colorButton_Click(object sender, EventArgs e)
        {
            if (sender is Button b)
            {
                selectedColor = b.BackColor;
                lblMessage.Text = "Выбран цвет: " + selectedColor.Name;
            }
        }

        private void customColorButton_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    selectedColor = cd.Color;
                    lblMessage.Text = "Выбран пользовательский цвет.";
                }
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            if (currentBitmap != null)
            {
                using (Graphics g = Graphics.FromImage(currentBitmap))
                {
                    g.Clear(Color.Transparent);
                }
                pictureBox1.Invalidate();
                lblMessage.Text = "Очищено";
            }
            else
            {
                pictureBox1.Image = null;
                lblMessage.Text = "Очищено";
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null) { MessageBox.Show("Нет изображения для сохранения"); return; }
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentBitmap.Save(sfd.FileName, ImageFormat.Png);
                    lblMessage.Text = "Сохранено: " + Path.GetFileName(sfd.FileName);
                }
            }
        }

        private void printButton_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null) { MessageBox.Show("Нет изображения для печати"); return; }

            using (PrintPreviewDialog ppd = new PrintPreviewDialog())
            using (PrintDialog pd = new PrintDialog())
            {
                ppd.Document = printDoc;
                pd.Document = printDoc;
                if (pd.ShowDialog() == DialogResult.OK)
                {
                    printDoc.Print();
                }
                else
                {
                    #pragma warning disable SYSLIB0001
                    ppd.ShowDialog();
                    #pragma warning restore SYSLIB0001
                }
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (currentBitmap == null) return;

            // Fit image to printable area while preserving aspect ratio
            Rectangle m = e.MarginBounds;
            int imgW = currentBitmap.Width;
            int imgH = currentBitmap.Height;

            float ratio = Math.Min((float)m.Width / imgW, (float)m.Height / imgH);
            int drawW = (int)(imgW * ratio);
            int drawH = (int)(imgH * ratio);
            int dx = m.Left + (m.Width - drawW) / 2;
            int dy = m.Top + (m.Height - drawH) / 2;

            e.Graphics.DrawImage(currentBitmap, new Rectangle(dx, dy, drawW, drawH));
        }
    }
}
