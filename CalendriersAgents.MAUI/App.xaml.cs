using Microsoft.Maui.Controls;

namespace CalendriersAgents.MAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        // ✅ Recommandé en .NET 8 / 9
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage());
        }
    }
}
