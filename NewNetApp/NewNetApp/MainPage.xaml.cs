namespace NewNetApp;

// Name: Nathan Bricknell
// File: MainPage.xaml.cs
// Date: December 9 2025
// Description: Creating a MAUI app that allows the user to input
//              their name and have it display at the top of the website.
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void helloButtonClicked(object sender, EventArgs e)
    {
        string name = NameEntry.Text;

        if (!string.IsNullOrWhiteSpace(name))
        {
            HelloLabel.Text = $"Hello, {name}!";
        }
        else
        {
            HelloLabel.Text = "Please enter a name.";
        }
    }

    private void resetButtonClicked(object sender, EventArgs e)
    {
        HelloLabel.Text = "Welcome!";
        NameEntry.Text = string.Empty;
    }
}