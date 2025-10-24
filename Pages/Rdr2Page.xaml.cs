using System;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace MAUIApp5.Pages
{
    public partial class Rdr2Page : ContentPage
    {
        public Rdr2Page()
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
            var url = "https://www.youtube.com/watch?v=eaW0tYpxyp0"; // RDR2 official trailer
            await Launcher.OpenAsync(new Uri(url));
        }
    }
}
