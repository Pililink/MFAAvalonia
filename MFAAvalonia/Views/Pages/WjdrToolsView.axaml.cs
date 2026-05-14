using Avalonia.Controls;
using MFAAvalonia.Helper;

namespace MFAAvalonia.Views.Pages;

public partial class WjdrToolsView : UserControl
{
    public WjdrToolsView()
    {
        DataContext = Instances.WjdrToolsViewModel;
        InitializeComponent();
    }
}
