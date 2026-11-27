using System.Windows;

namespace G26W12WPFMenu;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MenuViewModel(new MenuModel());
    }
}