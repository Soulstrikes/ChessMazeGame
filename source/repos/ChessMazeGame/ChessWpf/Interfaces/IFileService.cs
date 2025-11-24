using ChessMazeGame.Models;
using ChessWPF.Services;

namespace ChessWpf.Interfaces
{
    public interface IFileService
    {
        void Save(SaveData data, string path);
        SaveData? Load(string path);
    }
}
