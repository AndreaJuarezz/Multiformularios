using multiformulario.Models;

namespace multiformulario
{
    public partial class SecondPage : ContentPage
    {
        public SecondPage(CredentialsData credentials)
        {
            InitializeComponent();

            if (credentials != null)
            {
                LoginLabel.Text = credentials.Login;
                PasswordLabel.Text = credentials.Password;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
