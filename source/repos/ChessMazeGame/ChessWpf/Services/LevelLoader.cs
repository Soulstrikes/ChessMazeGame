using ChessMazeGame.Models;
using ChessMazeGame.Models.Enums;
using ChessMazeGame.Models.Interfaces;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ChessWPF.Services
{
    public static class LevelLoader
    {
        public static Level LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<LevelData>(json);
            if (data == null) return null;

            // Build board
            var board = new Board(data.Rows, data.Columns);

            // Fill pieces
            for (int r = 0; r < data.Rows; r++)
            {
                for (int c = 0; c < data.Columns; c++)
                {
                    string code = data.Pieces[r][c];
                    var piece = ParsePieceCode(code);
                    board.SetPiece(piece, new Position(r, c)); // <-- use SetPiece
                }
            }

            // Player
            var playerStartPos = new Position(data.Start.Row, data.Start.Column);
            var player = new Player(playerStartPos);

            // Goal
            var goalPos = new Position(data.End.Row, data.End.Column);

            return new Level(
                data.Name,
                data.Id,
                board,
                playerStartPos,
                goalPos,
                player
            );
        }

        private static IPiece ParsePieceCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.ToUpper() == "E")
                return new ChessPiece(PieceType.Empty, true); // empty square

            bool isWhite = code.StartsWith("w");
            string typeChar = code.Substring(1).ToUpper();

            PieceType type = typeChar switch
            {
                "R" => PieceType.Rook,
                "B" => PieceType.Bishop,
                "N" => PieceType.Knight,
                "K" => PieceType.King,
                "Q" => PieceType.Queen,
                "P" => PieceType.Pawn,
                _ => PieceType.Empty
            };

            return new ChessPiece(type, isWhite);
        }
    }

    // JSON mapping classes
    public class LevelData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Rows { get; set; }
        public int Columns { get; set; }
        public PositionData Start { get; set; }
        public PositionData End { get; set; }
        public List<List<string>> Pieces { get; set; }
    }

    public class PositionData
    {
        public int Row { get; set; }
        public int Column { get; set; }
    }
}
