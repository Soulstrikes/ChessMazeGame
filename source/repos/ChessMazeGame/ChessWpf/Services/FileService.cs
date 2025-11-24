using System;
using System.IO;
using System.Text.Json;
using ChessMazeGame.Models;
using ChessWpf.Interfaces;

namespace ChessWPF.Services
{
    public class FileService : IFileService
    {
        private readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public void Save(SaveData data, string path)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            string? folder = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(path, json);
        }

        public SaveData? Load(string path)
        {
            if (!File.Exists(path))
                return null;

            string json = File.ReadAllText(path);

            try
            {
                return JsonSerializer.Deserialize<SaveData>(json, options);
            }
            catch
            {
                return null;
            }
        }
    }
}
