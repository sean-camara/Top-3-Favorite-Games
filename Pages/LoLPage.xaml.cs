using System;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel; // for Launcher
using Microsoft.Maui.Controls;

namespace MAUIApp5.Pages
{
    public partial class LoLPage : ContentPage
    {
        public LoLPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Faster and smoother fade-in only (no translate + no double scale)
            await MainLayout.FadeTo(1, 200, Easing.CubicOut);
        }

        private async void OnWatchTrailerClicked(object sender, EventArgs e)
        {
            var url = "https://www.youtube.com/watch?v=BGtROJeMPeE"; // official League of Legends trailer
            await Launcher.OpenAsync(new Uri(url));
        }
    }
}
