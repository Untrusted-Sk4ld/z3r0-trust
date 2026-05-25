using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ZeroTrustPanic
{
    /// <summary>
    /// Panic configuration handling. Reads panic_config.json which defines safe directories (whitelist) and
    /// optional list of trusted node public keys.
    /// </summary>
    public class PanicConfig
    {
        public List<string> SafeDirectories { get; set; } = new();
        public Dictionary<string, string> TrustedNodePublicKeys { get; set; } = new();

        /// <summary>
        /// Loads configuration from the specified JSON file.
        /// </summary>
        /// <param name="configPath">Path to panic_config.json.</param>
        public static PanicConfig Load(string configPath)
        {
            if (!File.Exists(configPath))
                throw new FileNotFoundException($"Configuration file not found: {configPath}");

            var json = File.ReadAllText(configPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var config = JsonSerializer.Deserialize<PanicConfig>(json, options);
            if (config == null)
                throw new InvalidOperationException("Failed to deserialize panic configuration.");
            return config;
        }
    }
}
