using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace SteganographyKJB
{
    public partial class Form1 : Form
    {
        private Bitmap cryptImage;
        private const double lambda = 0.1; // Коэффициент для водяного знака
        int Length = 0;
        List<Point> positions;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    cryptImage = new Bitmap(ofd.FileName);
                    pictureBox.Image = cryptImage;
                }
            }
        }

        private void btnLenght_Click(object sender, EventArgs e)
        {
            if (cryptImage == null || string.IsNullOrEmpty(txtKey.Text) || txtKey.Text.Length != 2)
            {
                MessageBox.Show("Загрузите изображение и 2-буквенный ключ.");
                return;
            }

            if (string.IsNullOrEmpty(txtLength.Text))
            {
                positions = GeneratePixelPositions(cryptImage.Width, cryptImage.Height, cryptImage.Width * cryptImage.Height, txtKey.Text, 2);
                Length = positions.Count / 8;
                txtLength.Text = Length.ToString();
                return;
            }
            else
            {
                if (int.TryParse(txtLength.Text, out Length))
                {
                    if (Length > 0)
                    {
                        positions = GeneratePixelPositions(cryptImage.Width, cryptImage.Height, Length * 8, txtKey.Text, 2);
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Длина сообщения должна быть положительным числом.");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Длина сообщения должна быть положительным числом.");
                    return;
                }
            }
        }

        private void btnEmbedWatermark_Click(object sender, EventArgs e)
        {
            if (cryptImage == null || string.IsNullOrEmpty(txtWatermark.Text) || string.IsNullOrEmpty(txtKey.Text) || txtKey.Text.Length != 2)
            {
                MessageBox.Show("Загрузите изображение, введите текст водяного знака и 2-буквенный ключ.");
                return;
            }

            Bitmap watermarkedImage;
            if (Length >= txtWatermark.Text.Length)
            {
                watermarkedImage = EmbedWatermark(cryptImage, txtWatermark.Text, txtKey.Text);
                Length = txtWatermark.Text.Length;
                positions = GeneratePixelPositions(cryptImage.Width, cryptImage.Height, Length * 8, txtKey.Text, 2);
            }
            else
                watermarkedImage = EmbedWatermark(cryptImage, txtWatermark.Text.Substring(0, Length), txtKey.Text);
            pictureBox.Image = watermarkedImage;
        }

        private Bitmap EmbedWatermark(Bitmap image, string message, string key)
        {
            Bitmap result = new Bitmap(image);
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);
            StringBuilder binaryMessage = new StringBuilder();

            foreach (byte b in messageBytes)
            {
                binaryMessage.Append(Convert.ToString(b, 2).PadLeft(8, '0'));
            }

            //List<Point> positions = GeneratePixelPositions(image.Width, image.Height, binaryMessage.Length, key);

            for (int i = 0; i < binaryMessage.Length; i++)
            {
                Point pos = positions[i];
                Color pixelColor = result.GetPixel(pos.X, pos.Y);

                // Вычисляем яркость пикселя Y
                double Y = 0.3 * pixelColor.R + 0.59 * pixelColor.G + 0.11 * pixelColor.B;

                // Изменяем синий канал B на основе бита сообщения
                int B = pixelColor.B;
                if (binaryMessage[i] == '1')
                {
                    B = (int)(B + lambda * Y);
                }
                else
                {
                    B = (int)(B - lambda * Y);
                }

                // Ограничиваем значение B от 0 до 255
                B = Math.Min(255, Math.Max(0, B));

                // Устанавливаем измененный пиксель в изображении
                Color newColor = Color.FromArgb(pixelColor.R, pixelColor.G, B);
                result.SetPixel(pos.X, pos.Y, newColor);
            }

            return result;
        }

        private void btnExtractWatermark_Click(object sender, EventArgs e)
        {
            if (cryptImage == null || string.IsNullOrEmpty(txtKey.Text) || txtKey.Text.Length != 2)
            {
                MessageBox.Show("Загрузите исходное изображение и введите 2-буквенный ключ.");
                return;
            }

            string extractedMessage = ExtractWatermark((Bitmap)pictureBox.Image, txtKey.Text);
            MessageBox.Show("Извлеченное сообщение: " + extractedMessage);
        }

        private string ExtractWatermark(Bitmap image, string key)
        {
            StringBuilder binaryMessage = new StringBuilder();
            //List<Point> positions = GeneratePixelPositions(image.Width, image.Height, image.Width * image.Height, key);
            string str = "";


            for (int i = 0; i < positions.Count; i++)
            {
                Point pos = positions[i];
                Color cryptColor = image.GetPixel(pos.X, pos.Y);
                Color supposedColor = GetSupposedColor(image, pos.X, pos.Y, 2);

                // Сравнение яркости пикселей для определения бита
                bool differenceR = cryptColor.B > supposedColor.B;
                binaryMessage.Append(differenceR ? '1' : '0');

                if (binaryMessage.Length % 8 == 0 && binaryMessage.Length > 0)
                {
                    string tempStr = binaryMessage.ToString();
                    byte[] messageBytes = new byte[tempStr.Length / 8];
                    for (int j = 0; j < messageBytes.Length; j++)
                    {
                        messageBytes[j] = Convert.ToByte(tempStr.Substring(j * 8, 8), 2);
                        if (messageBytes[j] == 0) break;
                    }
                    str = Encoding.UTF8.GetString(messageBytes);
                }
                
            }
            return str;
        }

        private Color GetSupposedColor(Bitmap image, int X, int Y, int delta) //= image.GetPixel(X, Y);
        {                                                                     // = pixelColor.B;
            Color pixelColor;
            int totalB = 0;
            int count = 0;

            for (int x = X - delta; x <= X + delta; x++)
            {
                if (x == X || x < 0 || x >= image.Width)
                    continue;

                pixelColor = image.GetPixel(x, Y);
                totalB += pixelColor.B;
                count++;
            }

            for (int y = Y - delta; y <= Y + delta; y++)
            {
                if (y == Y || y < 0 || y >= image.Height)
                    continue;

                pixelColor = image.GetPixel(X, y);
                totalB += pixelColor.B;
                count++;
            }

            // Если соседей нет, возвращаем исходный пиксель
            if (count == 0)
                return image.GetPixel(X, Y);

            // Рассчитываем среднее значение синего канала
            int averageB = totalB / (4 * delta)/*count*/;

            // Ограничиваем значение B от 0 до 255
            averageB = Math.Min(255, Math.Max(0, averageB));

            // Создаем новый цвет на основе среднего значения B
            Color originalColor = image.GetPixel(X, Y);
            return Color.FromArgb(originalColor.R, originalColor.G, averageB);
        }

        private List<Point> GeneratePixelPositions(int width, int height, int messageLength, string key, int delta)
        {
            List<Point> positions = new List<Point>();

            // Определение начальных координат из ключа
            int startX = char.ToUpper(key[0]) - 'A';
            int startY = char.ToUpper(key[1]) - 'A';

            // Учитываем границы изображения с учетом дельты
            startX = Math.Max(delta, Math.Min(width - 1 - delta, startX));
            startY = Math.Max(delta, Math.Min(height - 1 - delta, startY));

            int x = startX;
            int y = startY;

            // Индекс для отслеживания позиции в сообщении
            int count = 0;

            // Цикл для выбора пикселей в шахматном порядке
            while (count < messageLength && y < height - delta)
            {
                if (x < width - delta)
                {
                    positions.Add(new Point(x, y));
                    count++;
                }

                // Переход в шахматном порядке
                x += 2; // Пропускаем один столбец

                // Если дошли до конца строки
                if (x >= width - delta)
                {
                    x = ((y - startY) % 2 == 0) ? startX + 1 : startX; // Сдвиг для шахматного узора
                    y += 1;
                }
            }

            return positions;
        }

        private void btnSaveImage_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null)
            {
                MessageBox.Show("Нет изображения для сохранения.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox.Image.Save(sfd.FileName);
                    MessageBox.Show("Изображение успешно сохранено.");
                }
            }
        }
    }
}
