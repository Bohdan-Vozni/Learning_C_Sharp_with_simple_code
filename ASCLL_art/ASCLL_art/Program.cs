using System;
using System.Drawing;
using System.Windows.Forms;

namespace ASCII_art
{
    internal class Program
    {
        private const double WIDTH_OFFSET = 2.5;
        private const int  MAX_WIDTH = 400;

        [STAThread]
        static void Main(string[] args)
        {
            var openFileDialod = new OpenFileDialog
            {
                Filter = " Images | *.bmp; *.png; *.jpg; *.JPEG; *.jfif"
            };

            while (true)
            {
               // Console.WriteLine("Press enter to start");
                Console.ReadLine();

                if (openFileDialod.ShowDialog() != DialogResult.OK) continue;

                Console.Clear();

                var bitmap = new Bitmap(openFileDialod.FileName);
                bitmap = ResizeBitmap(bitmap);
                bitmap.ToGrayscale();

                var converter = new BitmapToAsciiConverter(bitmap);
                var rows = converter.Convert();

                foreach (var row in rows)
                {
                    Console.WriteLine(row);
                }

                Console.SetCursorPosition(0, 0);

            }
        }
        private static Bitmap ResizeBitmap(Bitmap bitmap) 
        {
         
            var newHeight = bitmap.Height / WIDTH_OFFSET * MAX_WIDTH / bitmap.Width;
            if (bitmap.Width > MAX_WIDTH  || bitmap.Height > newHeight) bitmap = new Bitmap(bitmap, new Size(MAX_WIDTH, (int)newHeight));
            
            return bitmap;
            
        }
    }   
        

}
