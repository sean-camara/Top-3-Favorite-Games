using System;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace MAUIApp5.Pages
{
    public partial class TluPage : ContentPage
    {
        public TluPage()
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
            var url = "https://www.youtube.com/watch?v=W01L70IGBgE"; // The Last of Us official trailer
            await Launcher.OpenAsync(new Uri(url));
        }
    }
}
