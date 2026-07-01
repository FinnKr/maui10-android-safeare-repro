namespace AndroidSafeAreaRepro;

public partial class Page1 : ContentPage
{
	public Page1()
	{
		InitializeComponent();
	}

	private async void OnGoToPage2Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//page2");
	}
}
