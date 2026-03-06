using System.Windows;
using ReceiverApp.UI.ViewModels;

namespace ReceiverApp.UI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}