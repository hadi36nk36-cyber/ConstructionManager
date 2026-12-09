using Avalonia.Controls;
using ConstructionManager.Client.ViewModels;

namespace ConstructionManager.Client.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        this.Opened += (s, e) =>
        {
            if (DataContext is MainWindowViewModel vm)
            {
                vm.DataGridControl = this.FindControl<DataGrid>("MyDataGrid");
            }
        };
    }
}