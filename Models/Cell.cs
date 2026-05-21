using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MinesweeperApp.Models;

public class Cell : INotifyPropertyChanged
{
    private bool _isRevealed;
    private bool _isFlagged;

    public int Row { get; }
    public int Column { get; }
    public bool IsMine { get; set; }
    public int AdjacentMines { get; set; }

    public Cell(int row, int column)
    {
        Row = row;
        Column = column;
    }

    public bool IsRevealed
    {
        get => _isRevealed;
        set
        {
            if (_isRevealed == value) return;
            _isRevealed = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Content));
            OnPropertyChanged(nameof(BackgroundHex));
        }
    }

    public bool IsFlagged
    {
        get => _isFlagged;
        set
        {
            if (_isFlagged == value) return;
            _isFlagged = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Content));
        }
    }

    
    public string Content => IsRevealed
        ? (IsMine ? "💣" : (AdjacentMines > 0 ? AdjacentMines.ToString() : ""))
        : (IsFlagged ? "🚩" : "");

    public string BackgroundHex => IsRevealed
        ? (IsMine ? "#FF5252" : "#E0E0E0") 
        : "#9E9E9E"; 

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}