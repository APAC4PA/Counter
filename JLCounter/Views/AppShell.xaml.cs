using Microsoft.Maui.Controls;
using JLCounter.Views;

namespace JLCounter.Views
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Zarejestruj trasę dla CounterPage, aby Shell.Current.GoToAsync(nameof(Views.CounterPage)) działało
            Routing.RegisterRoute(nameof(CounterPage), typeof(CounterPage));
        }
    }
}
