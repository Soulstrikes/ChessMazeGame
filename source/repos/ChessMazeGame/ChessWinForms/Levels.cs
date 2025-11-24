using ChessMazeGame.Models;
using ChessMazeGame.Models.Enums;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ChessWinForms
{
    public static class Levels
    {
        public static List<Level> LoadLevels(string folderPath)
        {
            var levels = new List<Level>();
            var files = Directory.GetFiles(folderPath, "*.json");

            foreach (var file in files)
            {
                string json = File.ReadAllText(file);
                var levelData = JsonSerializer.Deserialize<LevelData>(json);
                if (levelData != null)
                {
                    levels.Add(CreateLevelFromData(levelData));
                }
            }

            return levels;
        }

        private static Level CreateLevelFromData(LevelData data)
        {
            int rows = data.Rows;
            int cols = data.Columns;

            // Create board
            var board = new Board(rows, cols);

            // Fill pieces
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    string code = data.Pieces[r][c];
                    IPiece piece = ParsePieceCode(code);
                    board.SetPiece(piece, new Position(r, c));
                }
            }

            // Create player at start
            var player = new Player(new Position(data.Start.Row, data.Start.Column));

            // Create level
            var endPos = new Position(data.End.Row, data.End.Column);
            return new Level(data.Name, data.Id, board, player.CurrentPosition, endPos, player);
        }

        private static IPiece ParsePieceCode(string code)
        {
            if (code == "E") return new ChessPiece(PieceType.Empty, false);
            bool isWhite = code.StartsWith("w");
            string typeChar = code.Substring(1);
            PieceType type = typeChar switch
            {
                "K" => PieceType.King,
                "Q" => PieceType.Queen,
                "R" => PieceType.Rook,
                "B" => PieceType.Bishop,
                "N" => PieceType.Knight,
                "P" => PieceType.Pawn,
                _ => PieceType.Empty
            };
            return new ChessPiece(type, isWhite);
        }

        // Helper class to match JSON
        private class LevelData
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Rows { get; set; }
            public int Columns { get; set; }
            public Position Start { get; set; }
            public Position End { get; set; }
            public string[][] Pieces { get; set; }
        }
    }
}
