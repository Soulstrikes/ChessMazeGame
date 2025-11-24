using ChessMazeGame.Models;
using ChessMazeGame.Models.Enums;
using ChessWinForms.Data;
using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;

namespace ChessWinForms
{
    public class GameController
    {
        public Game Game { get; private set; }

        // Timer fields
        private System.Windows.Forms.Timer timer;
        private DateTime timerStartTime;
        private int accumulatedSeconds; // stores total seconds before current timer run

        public int elapsedSeconds => accumulatedSeconds + (int)(DateTime.Now - timerStartTime).TotalSeconds;

        // Internal move count to avoid relying on DB for counting
        public int MoveCount { get; private set; }

        public GameController(Game game)
        {
            Game = game;

            // Initialize move count from existing move history
            MoveCount = Program.Db.MoveHistories
                .Count(m => m.LevelId == Game.CurrentLevel.Id);

            // Setup timer
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // 1 sec
            timer.Tick += Timer_Tick;

            accumulatedSeconds = 0;
        }

        // TIMER methods
        public void StartTimer()
        {
            timerStartTime = DateTime.Now;
            timer.Start();
        }

        public void StopTimer()
        {
            timer.Stop();
            accumulatedSeconds += (int)(DateTime.Now - timerStartTime).TotalSeconds;
        }

        public void ResetTimer()
        {
            timer.Stop();
            accumulatedSeconds = 0;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // No longer incrementing elapsedSeconds here.
            // Use 'elapsedSeconds' property directly for UI updates.
        }

        // Level management
        public void RestartLevel()
        {
            Game.ResetLevel();
            ResetTimer();
            StartTimer();

            var oldMoves = Program.Db.MoveHistories.Where(m => m.LevelId == Game.CurrentLevel.Id).ToList();
            Program.Db.MoveHistories.RemoveRange(oldMoves);

            var oldPlacements = Program.Db.PiecePlacements.Where(p => p.LevelId == Game.CurrentLevel.Id).ToList();
            Program.Db.PiecePlacements.RemoveRange(oldPlacements);

            Program.Db.SaveChanges();

            MoveCount = 0;
        }

        public void LoadLevel(Level level)
        {
            if (level == null) return;

            ResetTimer();
            StartTimer();

            var oldMoves = Program.Db.MoveHistories.Where(m => m.LevelId == level.Id).ToList();
            Program.Db.MoveHistories.RemoveRange(oldMoves);

            var oldPieces = Program.Db.PiecePlacements.Where(p => p.LevelId == level.Id).ToList();
            Program.Db.PiecePlacements.RemoveRange(oldPieces);

            Program.Db.SaveChanges();

            Game.LoadLevel(level);

            for (int r = 0; r < level.Board.Rows; r++)
            {
                for (int c = 0; c < level.Board.Columns; c++)
                {
                    var piece = level.Board.GetPieceAt(new Position(r, c));
                    if (piece.Type != PieceType.Empty)
                    {
                        Program.Db.PiecePlacements.Add(new PiecePlacement
                        {
                            LevelId = level.Id,
                            Row = r,
                            Col = c,
                            PieceCode = piece.IsWhite ? "w" + piece.Type.ToString()[0] : "b" + piece.Type.ToString()[0],
                            Time = DateTime.Now
                        });
                    }
                }
            }
            Program.Db.SaveChanges();

            MoveCount = 0;
        }

        // Movement
        public bool MovePlayerTo(int row, int col)
        {
            var oldPos = GetPlayerPosition();
            bool moved = Game.Move(new Position(row, col));

            if (moved)
            {
                var newPos = GetPlayerPosition();

                Program.Db.MoveHistories.Add(new MoveHistory
                {
                    LevelId = Game.CurrentLevel.Id,
                    FromRow = oldPos.Row,
                    FromCol = oldPos.Column,
                    ToRow = newPos.Row,
                    ToCol = newPos.Column,
                    Time = DateTime.Now
                });
                Program.Db.SaveChanges();

                MoveCount++;
            }

            return moved;
        }

        public int GetMoveCount()
        {
            return MoveCount;
        }

        public Position GetPlayerPosition() =>
            Game.CurrentLevel.Player.CurrentPosition as Position;

        public Position GetGoalPosition() =>
            Game.CurrentLevel.EndPosition as Position;

        // Save and Load
        public void SaveGame(string filePath)
        {
            StopTimer();

            var playerPos = GetPlayerPosition();

            var saveData = new GameSaveData
            {
                LevelId = Game.CurrentLevel.Id,
                PlayerRow = playerPos.Row,
                PlayerColumn = playerPos.Column,
                MoveCount = MoveCount,
                ElapsedSeconds = elapsedSeconds
            };

            string json = JsonSerializer.Serialize(saveData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);

            Program.Db.FileLogs.Add(new FileLog
            {
                FileName = filePath,
                Operation = "Save",
                Time = DateTime.Now
            });
            Program.Db.SaveChanges();

            StartTimer();
        }

        public int LoadGame(string filePath, List<Level> allLevels)
        {
            if (!File.Exists(filePath)) return -1;

            var saveData = JsonSerializer.Deserialize<GameSaveData>(File.ReadAllText(filePath));
            if (saveData == null) return -1;

            LoadGame(saveData, allLevels);

            Program.Db.FileLogs.Add(new FileLog
            {
                FileName = filePath,
                Operation = "Load",
                Time = DateTime.Now
            });
            Program.Db.SaveChanges();

            return saveData.ElapsedSeconds;
        }

        public void LoadGame(GameSaveData saveData, List<Level> allLevels)
        {
            if (saveData == null) return;

            var level = allLevels.Find(l => l.Id == saveData.LevelId);
            if (level == null) return;

            var oldMoves = Program.Db.MoveHistories.Where(m => m.LevelId == level.Id).ToList();
            Program.Db.MoveHistories.RemoveRange(oldMoves);

            var oldPieces = Program.Db.PiecePlacements.Where(p => p.LevelId == level.Id).ToList();
            Program.Db.PiecePlacements.RemoveRange(oldPieces);

            Program.Db.SaveChanges();

            Game = new Game(level, saveData.MoveCount);
            Game.CurrentLevel.Player.SetPosition(new Position(saveData.PlayerRow, saveData.PlayerColumn));

            accumulatedSeconds = saveData.ElapsedSeconds;
            MoveCount = saveData.MoveCount;

            StartTimer();
        }

        // Logs
        public List<MoveHistory> GetLastMoves(int count = 10)
        {
            return Program.Db.MoveHistories
                .Where(m => m.LevelId == Game.CurrentLevel.Id)
                .OrderByDescending(m => m.Time)
                .Take(count)
                .OrderBy(m => m.Time)
                .ToList();
        }

        public List<FileLog> GetRecentFileLogs(int count = 10)
        {
            return Program.Db.FileLogs
                .OrderByDescending(f => f.Time)
                .Take(count)
                .ToList();
        }

        // Undo
        public bool UndoLastMove()
        {
            var lastMove = Program.Db.MoveHistories
                .Where(m => m.LevelId == Game.CurrentLevel.Id)
                .OrderByDescending(m => m.Time)
                .FirstOrDefault();

            if (lastMove == null) return false;

            Game.CurrentLevel.Player.SetPosition(new Position(lastMove.FromRow, lastMove.FromCol));

            Program.Db.MoveHistories.Remove(lastMove);
            Program.Db.SaveChanges();

            MoveCount = Math.Max(0, MoveCount - 1);

            return true;
        }
    }
}
