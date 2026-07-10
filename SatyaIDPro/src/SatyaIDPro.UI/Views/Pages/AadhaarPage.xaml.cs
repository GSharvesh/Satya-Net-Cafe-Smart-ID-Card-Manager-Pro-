using SatyaIDPro.UI.ViewModels.Pages;
using System.Windows;
using System.Windows.Controls;

namespace SatyaIDPro.UI.Views.Pages;

public partial class AadhaarPage : UserControl
{
    public AadhaarPage() => InitializeComponent();

    private async void Grid_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files?.Length > 0 && DataContext is AadhaarViewModel vm)
                await vm.DropFileCommand.ExecuteAsync(files[0]);
        }
    }
}
