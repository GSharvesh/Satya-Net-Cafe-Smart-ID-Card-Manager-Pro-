using SatyaIDPro.UI.ViewModels.Pages;
using System.Windows; using System.Windows.Controls;
namespace SatyaIDPro.UI.Views.Pages;
public partial class DrivingLicencePage : UserControl
{
    public DrivingLicencePage() => InitializeComponent();
    private async void Grid_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files?.Length > 0 && DataContext is DrivingLicenceViewModel vm)
                await vm.DropFileCommand.ExecuteAsync(files[0]);
        }
    }
}
