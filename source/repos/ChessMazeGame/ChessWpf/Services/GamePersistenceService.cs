using ChessMazeGame.Models;
using ChessMazeGame.Models.Interfaces;
using ChessWPF.Services;
using ChessWpf.Interfaces;

public class GamePersistenceService : IGamePersistence
{
    private readonly IFileService fileService;

    public GamePersistenceService(IFileService fileService)
    {
        this.fileService = fileService ?? throw new ArgumentNullException(nameof(fileService));
    }

    public void Save(Game game, string path)
    {
        if (game == null || string.IsNullOrEmpty(path)) return;

        var player = game.CurrentLevel.Player;
        var data = new SaveData
        {
            LevelId = game.CurrentLevel.Id,
            PlayerRow = player.CurrentPosition.Row,
            PlayerColumn = player.CurrentPosition.Column,
            MoveCount = game.GetMoveCount(),
            ElapsedTimeSeconds = game.ElapsedTimeSeconds,
            SavedAt = DateTime.Now
        };

        fileService.Save(data, path);
    }

    public bool Load(Game game, string path, ILevel level)
    {
        if (game == null || level == null || string.IsNullOrEmpty(path)) return false;

        var data = fileService.Load(path);
        if (data == null) return false;

        game.LoadLevel(level, data.MoveCount);
        level.Player.SetPosition(new Position(data.PlayerRow, data.PlayerColumn));

        game.ElapsedTimeSeconds = data.ElapsedTimeSeconds;
        game.LastStartTime = DateTime.Now;
        game.IsTimerRunning = true;

        game.SetMoveCount(data.MoveCount);
        return true;
    }
}
