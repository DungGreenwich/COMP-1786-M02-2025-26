using Microsoft.Maui.Graphics;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System;

namespace Courseworks
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        App thisApp = Microsoft.Maui.Controls.Application.Current as App;
        private MySQLiteDatabase myDB;

        public MainPage()
        {
            InitializeComponent();

            if (thisApp != null && thisApp.HikeList == null)
                thisApp.HikeList = new ObservableCollection<Hike>();

            myDB = new MySQLiteDatabase();
        }

        private async void btnSubmit_Clicked(object sender, EventArgs e)
        {
            var response = await DisplayAlert("Confirmation", "Do you want to submit?", "OK", "Cancel");
            if (!response)
                return;

            // Read values safely
            var name = txtName?.Text?.Trim() ?? string.Empty;
            var location = txtLocation?.Text?.Trim() ?? string.Empty;
            var numberOfPeople = txtNumberPeople?.Text?.Trim() ?? string.Empty;
            var date = dtpDateOfHike?.Date ?? DateTime.Now;
            bool pets = chkPets?.IsChecked == true;
            bool parking = chkParking?.IsChecked == true;

            // Difficulty from picker (named cbxDifficulty in XAML)
            var difficulty = cbxDifficulty?.SelectedItem?.ToString() ?? string.Empty;

            // Parse distance (e.g. "5 km" or "5.2") into double
            double distance = 0;
            var travelText = txtTravelLength?.Text ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(travelText))
            {
                var digits = new string(travelText.Where(c => char.IsDigit(c) || c == '.' || c == ',').ToArray());
                if (!string.IsNullOrWhiteSpace(digits))
                {
                    digits = digits.Replace(',', '.');
                    double.TryParse(digits, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out distance);
                }
            }

            var hike = new Hike(0, name, location, numberOfPeople, date, pets, distance, difficulty, pets, parking);

            try
            {
                var newId = myDB.insertHike(hike);
                if (newId > 0)
                    hike.HikeId = newId;

                if (thisApp != null)
                    thisApp.HikeList.Add(hike);

                await DisplayAlert("Information", "Information submitted", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to save hike: {ex.Message}", "OK");
            }
        }

        private void btnView_Clicked(object sender, EventArgs e)
        {
            Navigation.PushModalAsync(new HikeList(), true);
        }

        private void btnLoad_Hike_Clicked(object sender, EventArgs e)
        {
            thisApp.HikeList = myDB.loadHike();
        }
    }
}
