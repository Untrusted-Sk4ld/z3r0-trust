using System;
using System.IO;

namespace ZeroTrustPanic
{
    class Program
    {
        static void PrintHelp()
        {
            Console.WriteLine("ZeroTrustPanic CLI");
            Console.WriteLine("Usage: zerotrustpanic <command> [options]");
            Console.WriteLine("Commands:");
            Console.WriteLine("  init <keys-dir>          Generate a new Ed25519 key pair and save it");
            Console.WriteLine("  shred <path>             Securely delete the specified file or directory");
            Console.WriteLine("  help                     Show help message");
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
                            Console.Error.WriteLine("Error: missing <keys-dir> argument.");
                            return 1;
                        }
                        var keysDir = args[1];
                        var node = new NodeIdentity();
                        node.Save(keysDir);
                        Console.WriteLine($"Generated keys saved to: {Path.GetFullPath(keysDir)}");
                        node.Dispose();
                        break;

                    case "shred":
                        if (args.Length < 2)
                        {
                            Console.Error.WriteLine("Error: missing <path> argument.");
                            return 1;
                        }
                        var targetPath = args[1];
                        if (File.Exists(targetPath))
                        {
                            Shredder.SecureDelete(targetPath);
                            Console.WriteLine($"File securely deleted: {targetPath}");
                        }
                        else if (Directory.Exists(targetPath))
                        {
                            // Recursively shred files in the directory
                            foreach (var file in Directory.GetFiles(targetPath, "*", SearchOption.AllDirectories))
                            {
                                Shredder.SecureDelete(file);
                            }
                            Console.WriteLine($"Directory securely cleaned: {targetPath}");
                        }
                        else
                        {
                            Console.Error.WriteLine($"Error: path not found: {targetPath}");
                            return 1;
                        }
                        break;

                    default:
                        Console.Error.WriteLine($"Unknown command: {command}");
                        PrintHelp();
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Fatal error: {ex.Message}");
                return 1;
            }
            return 0;
        }
    }
}
