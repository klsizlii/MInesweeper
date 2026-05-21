using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MinesweeperApp.Models;

namespace MinesweeperApp;

public partial class MainWindow : Window
{
    private GameEngine _gameEngine;

    public MainWindow()
    {
        InitializeComponent();

        
        _gameEngine = new GameEngine(10, 10, 10);

        
        DataContext = _gameEngine;
        BoardControl.ItemsSource = _gameEngine.Board;
    }

    private void BtnNewGame_Click(object sender, RoutedEventArgs e)
    {
        _gameEngine.StartNewGame();
        UpdateStatusText();
    }

    private void Cell_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: Cell cell })
        {
            _gameEngine.RevealCell(cell);
            UpdateStatusText();
        }
    }

    private void Cell_RightClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is Button { DataContext: Cell cell })
        {
            _gameEngine.ToggleFlag(cell);
            UpdateStatusText();
        }
    }

    private void UpdateStatusText()
    {
        TxtStatus.Text = _gameEngine.State switch
        {
            GameState.Playing => "Статус: Игра идет",
            GameState.Won => "Победа! 🎉",
            GameState.Lost => "Поражение! 💥",
            _ => TxtStatus.Text
        };

        if (_gameEngine.State == GameState.Won)
            TxtStatus.Foreground = Brushes.Green;
        else if (_gameEngine.State == GameState.Lost)
            TxtStatus.Foreground = Brushes.Red;
        else
            TxtStatus.Foreground = Brushes.Black;
    }
}