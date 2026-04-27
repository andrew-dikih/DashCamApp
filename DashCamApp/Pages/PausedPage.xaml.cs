using DashCamApp.ViewModels;

namespace DashCamApp.Pages;

public partial class PausedPage : ContentPage
{
    public PausedPage(PausedViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
