using System;
using ZeroTrustPanic;

namespace ZeroTrustPanicCli
{
    class Program
    {
        static void PrintHelp()
        {
            Console.WriteLine("ZeroTrustPanic CLI");
            Console.WriteLine("Kullanım: zerotrustpanic <komut> [seçenekler]");
            Console.WriteLine("Komutlar:");
            Console.WriteLine("  init <keys-dir>          Yeni Ed25519 anahtar çifti oluştur ve kaydet");
            Console.WriteLine("  shred <path>             Belirtilen dosya/dizini güvenli sil");
            Console.WriteLine("  help                     Yardım mesajını göster");
        }

        static int Main(string[] args)
        {
            if (args.Length == 0 || args[0].Equals("help", StringComparison.OrdinalIgnoreCase))
            {
                PrintHelp();
                return 0;
            }

            var command = args[0].ToLowerInvariant();
            try
            {
                switch (command)
                {
                    case "init":
                        if (args.Length < 2)
                        {
                            Console.Error.WriteLine("Hata: <keys-dir> parametresi eksik.");
                            return 1;
                        }
                        ZeroTrustPanicEngine.Init(args[1]);
                        Console.WriteLine($"Anahtarlar oluşturuldu ve {args[1]} konumuna kaydedildi.");
                        break;

                    case "shred":
                        if (args.Length < 2)
                        {
                            Console.Error.WriteLine("Hata: <path> parametresi eksik.");
                            return 1;
                        }
                        ZeroTrustPanicEngine.Shred(args[1]);
                        Console.WriteLine($"{args[1]} güvenli bir şekilde silindi.");
                        break;

                    default:
                        Console.Error.WriteLine($"Bilinmeyen komut: {command}");
                        PrintHelp();
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Kritik hata: {ex.Message}");
                return 1;
            }
            return 0;
        }
    }
}
