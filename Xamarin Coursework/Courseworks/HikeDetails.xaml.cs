using Microsoft.Maui.Graphics;

namespace Courseworks;

public partial class HikeDetails : ContentPage
{
    App thisApp = Microsoft.Maui.Controls.Application.Current as App;
    public HikeDetails()
	{
		InitializeComponent();
	}
	public HikeDetails(Hike hike)
	{
		InitializeComponent();
        gridHike.BindingContext = hike;
    }

    private void OnEditClicked(object sender, EventArgs e)
    {
        if (gridHike.BindingContext is Hike h)
        {
            Navigation.PushModalAsync(new HikeEdit(h), true);
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (gridHike.BindingContext is Hike h)
        {
            var ok = await DisplayAlert("Confirm", "Delete this hike?", "Yes", "No");
            if (!ok) return;

            var db = new MySQLiteDatabase();
            db.deleteHike(h.HikeId);
            if (thisApp != null)
            {
                var toRemove = thisApp.HikeList.FirstOrDefault(x => x.HikeId == h.HikeId);
                if (toRemove != null) thisApp.HikeList.Remove(toRemove);
            }

            await Navigation.PopModalAsync(true);
        }
    }
}