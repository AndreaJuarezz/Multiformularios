using multiformulario.Models;

namespace multiformulario
{
    public partial class MainPage : ContentPage
    {
        // Credenciales predefinidas
        private const string ValidLogin = "peludo";
        private const string ValidPassword = "123";

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text;
            string password = PasswordEntry.Text;

            // Validar credenciales
            if (username == ValidLogin && password == ValidPassword)
            {
                // Crear objeto con los datos
                var credentials = new CredentialsData
                {
                    Login = username,
                    Password = password
                };

                // Navegar a la segunda página
                await Navigation.PushAsync(new SecondPage(credentials));
            }
            else
            {
                // Mostrar alerta de error
                await DisplayAlert(
                    "Login Failed",
                    "Invalid username or password. Please try again.",
                    "OK"
                );

                // Limpiar los campos
                UsernameEntry.Text = string.Empty;
                PasswordEntry.Text = string.Empty;
                UsernameEntry.Focus();
            }
        }
    }
}
