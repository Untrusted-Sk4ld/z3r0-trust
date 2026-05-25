using System;
using System.IO;
using System.Security.Cryptography;

namespace ZeroTrustPanic
{
    public static class Shredder
    {
        // Overwrite a file with random data and then zeros (DoD 5220.22-M 3-pass)
        public static void SecureDelete(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var fileInfo = new FileInfo(filePath);
            long length = fileInfo.Length;
            var rng = RandomNumberGenerator.Create();
            byte[] buffer = new byte[4096];

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Write))
            {
                // Pass 1: random bytes
                for (long i = 0; i < length; i += buffer.Length)
                {
                    rng.GetBytes(buffer);
                    int writeSize = (int)Math.Min(buffer.Length, length - i);
                    stream.Write(buffer, 0, writeSize);
                }
                stream.Flush();

                // Pass 2: zeros
                stream.Position = 0;
                Array.Clear(buffer, 0, buffer.Length);
                for (long i = 0; i < length; i += buffer.Length)
                {
                    int writeSize = (int)Math.Min(buffer.Length, length - i);
                    stream.Write(buffer, 0, writeSize);
                }
                stream.Flush();

                // Pass 3: random bytes again
                stream.Position = 0;
                for (long i = 0; i < length; i += buffer.Length)
                {
                    rng.GetBytes(buffer);
                    int writeSize = (int)Math.Min(buffer.Length, length - i);
                    stream.Write(buffer, 0, writeSize);
                }
                stream.Flush();
            }

            // Finally delete the file
            File.Delete(filePath);
        }
    }
}
