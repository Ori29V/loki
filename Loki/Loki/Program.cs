using System;
using System.Drawing;
using System.IO.Pipelines;
using System.Runtime.InteropServices;
using System.Threading.Channels;
namespace Loki
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // args[0] is the message and args[1] is the image path
            byte[] byteArray = System.Text.Encoding.UTF8.GetBytes(args[0]);
            using (Bitmap bitmap = new Bitmap(args[1]))
            {
                bool flag = ChangeLsb(byteArray, bitmap, args[1], args[2]);
                if (flag)
                {
                    Console.WriteLine("Message successfully embedded in the image.");
                }
                else
                {
                    Console.WriteLine("Failed to embed the message in the image.");
                }
            }
          
        }

       public static bool ChangeLsb(byte[] bytes,Bitmap bitmap,string filePath,string resPath)
        {
            int bitIndex = 0;
            int totalBits = bytes.Length * 8; // Total number of bits to embed
            Color pixel;

            if (bytes.Length * 8 > bitmap.Width * bitmap.Height * 3)//checking that the message can fit in the image
            {
                Console.WriteLine("The image is too small to hold the data.");
                return false;
            }
            for(int y = 0 ; y < bitmap.Height; y++)
            {
                for(int x = 0; x < bitmap.Width; x++)
                {
                     pixel = bitmap.GetPixel(x, y);// Get the current pixel's color

                    int r = pixel.R;
                    int g = pixel.G;
                    int b = pixel.B;

                    if (bitIndex < totalBits)
                    {
                        int currentByte = bytes[bitIndex / 8]; //taking the current byte from the byte array
                        int bit = (currentByte >> (7 - (bitIndex % 8))) & 1;

                        r = (r & 0xFE) | bit;                        // Inject bit into LSB of Red

                        bitIndex++;
                    }

                    if (bitIndex < totalBits)
                    {
                        int currentByte = bytes[bitIndex / 8];
                        int bit = (currentByte >> (7 - (bitIndex % 8))) & 1;

                        g = (g & 0xFE) | bit;                     // Inject bit into LSB of Green

                        bitIndex++;
                    }

                    if (bitIndex < totalBits)
                    {
                        int currentByte = bytes[bitIndex / 8];
                        int bit = (currentByte >> (7 - (bitIndex % 8))) & 1;                   // Inject bit into LSB of Blue


                        b = (b & 0xFE) | bit;
                        bitIndex++;
                    }

                    // Update the pixel only if we actually changed something
                    bitmap.SetPixel(x, y, Color.FromArgb(pixel.A, r, g, b));

                    // If we've processed all bits, we can exit both loops
                    if (bitIndex >= totalBits)
                    {
                        goto Finished;
                    }
                }
            }



        Finished:
            try 
            {
                bitmap.Save(resPath, System.Drawing.Imaging.ImageFormat.Png);

            }
            catch (ExternalException ex)
            {
                Console.WriteLine($"Error saving the image: {ex.Message}");
                return false;
            }
            return true;

        }
    }
}
