using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Courseworks;

public partial class HikeList : ContentPage
{
    App thisApp = Microsoft.Maui.Controls.Application.Current as App;
    public HikeList()
	{
		InitializeComponent();
        collectionView.ItemsSource = thisApp.HikeList;
    }

    private async void OnDeleteAllClicked(object sender, EventArgs e)
    {
        var ok = await DisplayAlert("Confirm", "Delete all hikes from database?", "Yes", "No");
        if (!ok) return;

        try
        {
            var db = new MySQLiteDatabase();
            db.deleteAllHikes();
            thisApp.HikeList.Clear();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to delete all: {ex.Message}", "OK");
        }
    }
    private void collectionView_SelectionChanged(Object sender, SelectionChangedEventArgs e)
    {
        Hike selectedHike = (Hike)collectionView.SelectedItem;
        Navigation.PushModalAsync(new HikeDetails(selectedHike), true);
    }

    private async void OnOptionsClicked(object sender, EventArgs e)
    {
        var action = await DisplayActionSheet("Options", "Cancel", null, "Delete All Hikes", "Refresh");
        if (action == "Delete All Hikes")
        {
            var ok = await DisplayAlert("Confirm", "Delete all hikes from database?", "Yes", "No");
            if (ok)
            {
                var db = new MySQLiteDatabase();
                db.deleteAllHikes();
                thisApp.HikeList.Clear();
            }
        }
        else if (action == "Refresh")
        {
            var db = new MySQLiteDatabase();
            thisApp.HikeList = db.loadHike();
            collectionView.ItemsSource = thisApp.HikeList;
        }
    }

    private void OnEditClicked(object sender, EventArgs e)
    {
            if (sender is MenuItem mi && mi.CommandParameter is Hike h)
        {
            Navigation.PushModalAsync(new Courseworks.HikeEdit(h), true);
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is MenuItem mi && mi.CommandParameter is int id)
        {
            var ok = await DisplayAlert("Confirm", "Delete this hike?", "Yes", "No");
            if (ok)
            {
                var db = new MySQLiteDatabase();
                db.deleteHike(id);
                var toRemove = thisApp.HikeList.FirstOrDefault(x => x.HikeId == id);
                if (toRemove != null) thisApp.HikeList.Remove(toRemove);
            }
        }
    }
}