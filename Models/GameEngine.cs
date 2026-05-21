using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace MinesweeperApp.Models;

public class GameEngine
{
    public ObservableCollection<Cell> Board { get; } = new();
    public int Rows { get; }
    public int Columns { get; }
    public int TotalMines { get; }

    public GameState State { get; private set; }
    private bool _isFirstClick = true;

    public GameEngine(int rows = 10, int columns = 10, int mines = 10)
    {
        Rows = rows;
        Columns = columns;
        TotalMines = mines;
        StartNewGame();
    }

    public void StartNewGame()
    {
        State = GameState.Playing;
        _isFirstClick = true;
        Board.Clear();

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                Board.Add(new Cell(r, c));
            }
        }
    }

    public void RevealCell(Cell cell)
    {
        if (State != GameState.Playing || cell.IsRevealed || cell.IsFlagged) return;

        if (_isFirstClick)
        {
            GenerateMines(cell);
            _isFirstClick = false;
        }

        cell.IsRevealed = true;

        if (cell.IsMine)
        {
            State = GameState.Lost;
            RevealAllMines();
            return;
        }

        if (cell.AdjacentMines == 0)
        {
            FloodFill(cell.Row, cell.Column);
        }

        CheckWinCondition();
    }

    public void ToggleFlag(Cell cell)
    {
        if (State != GameState.Playing || cell.IsRevealed) return;
        cell.IsFlagged = !cell.IsFlagged;
    }

    private void GenerateMines(Cell safeCell)
    {
        var random = new Random();
        int minesPlaced = 0;

        while (minesPlaced < TotalMines)
        {
            int r = random.Next(Rows);
            int c = random.Next(Columns);
            var cell = GetCell(r, c);

            
            if (cell != null && !cell.IsMine && cell != safeCell)
            {
                cell.IsMine = true;
                minesPlaced++;
            }
        }

        CalculateNumbers();
    }

    private void CalculateNumbers()
    {
        foreach (var cell in Board)
        {
            if (cell.IsMine) continue;

            int mineCount = 0;
            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    var neighbor = GetCell(cell.Row + dr, cell.Column + dc);
                    if (neighbor != null && neighbor.IsMine) mineCount++;
                }
            }
            cell.AdjacentMines = mineCount;
        }
    }

    private void FloodFill(int row, int col)
    {
        for (int dr = -1; dr <= 1; dr++)
        {
            for (int dc = -1; dc <= 1; dc++)
            {
                var neighbor = GetCell(row + dr, col + dc);
                if (neighbor != null && !neighbor.IsRevealed && !neighbor.IsFlagged)
                {
                    neighbor.IsRevealed = true;
                    if (neighbor.AdjacentMines == 0)
                    {
                        FloodFill(neighbor.Row, neighbor.Column);
                    }
                }
            }
        }
    }

    private void CheckWinCondition()
    {
        if (Board.Count(c => !c.IsRevealed) == TotalMines)
        {
            State = GameState.Won;
            foreach (var cell in Board.Where(c => c.IsMine))
            {
                cell.IsFlagged = true; 
            }
        }
    }

    private void RevealAllMines()
    {
        foreach (var cell in Board.Where(c => c.IsMine))
        {
            cell.IsRevealed = true;
        }
    }

    private Cell? GetCell(int row, int col)
    {
        if (row < 0 || row >= Rows || col < 0 || col >= Columns) return null;
        return Board[row * Columns + col];
    }
}