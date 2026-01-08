using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaApplication1.ViewModels;

namespace AvaloniaApplication1;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel = new();

    public MainWindow()
    {
        DataContext = _viewModel;
        InitializeComponent();
    }

    private void EmptyPageButton_OnClick(object? sender, RoutedEventArgs e)
    {
        _viewModel.CurrentPage = new EmptyPageViewModel();
    }

    private void ComboBoxButton_OnClick(object? sender, RoutedEventArgs e)
    {
        _viewModel.CurrentPage = new ComboBoxPageViewModel();
    }
}