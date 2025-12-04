using Microsoft.Maui.Controls;
using System.Globalization;
using System.Linq;

namespace Courseworks
{
    public partial class HikeEdit : ContentPage
    {
        private Hike current;
        private MySQLiteDatabase db;
        App thisApp = Microsoft.Maui.Controls.Application.Current as App;
        public HikeEdit(Hike hike)
        {
            InitializeComponent();
            current = hike;
            db = new MySQLiteDatabase();
            LoadHike();
        }

        void LoadHike()
        {
            txtName.Text = current.HikeName;
            txtLocation.Text = current.Location;
            dtpDate.Date = current.HikeDate;
            txtTravelLength.Text = current.Distance.ToString(CultureInfo.InvariantCulture);
            cbxDifficulty.SelectedItem = current.Difficulty;
            chkPets.IsChecked = current.Pets;
            chkParking.IsChecked = current.ParkingAvailable;
        }

        private async void btnSave_Clicked(object sender, System.EventArgs e)
        {
            // simple validation could be added
            current.HikeName = txtName.Text?.Trim() ?? string.Empty;
            current.Location = txtLocation.Text?.Trim() ?? string.Empty;
            current.NumberofPeople = txtNumberOfPeople.Text?.Trim() ?? string.Empty;
            current.HikeDate = dtpDate.Date;
            double dist = 0;
            double.TryParse(txtTravelLength.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out dist);
            current.Distance = dist;
            current.Difficulty = cbxDifficulty.SelectedItem?.ToString() ?? string.Empty;
            current.Pets = chkPets.IsChecked;
            current.ParkingAvailable = chkParking.IsChecked;

            db.updateHike(current);
            // refresh app list item if present
            var item = thisApp.HikeList.FirstOrDefault(x => x.HikeId == current.HikeId);
            if (item != null)
            {
                var idx = thisApp.HikeList.IndexOf(item);
                thisApp.HikeList[idx] = current;
            }

            await DisplayAlert("Saved", "Hike updated", "OK");
            await Navigation.PopModalAsync(true);
        }

        private async void btnDelete_Clicked(object sender, System.EventArgs e)
        {
            var ok = await DisplayAlert("Confirm", "Delete this hike?", "Yes", "No");
            if (!ok) return;
            db.deleteHike(current.HikeId);
            var item = thisApp.HikeList.FirstOrDefault(x => x.HikeId == current.HikeId);
            if (item != null) thisApp.HikeList.Remove(item);
            await Navigation.PopModalAsync(true);
        }

        private async void btnCancel_Clicked(object sender, System.EventArgs e)
        {
            await Navigation.PopModalAsync(true);
        }
    }
}
