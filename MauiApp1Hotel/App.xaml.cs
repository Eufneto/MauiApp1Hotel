using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1Hotel
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Garantir que MainPage esteja definido antes de chamar base.CreateWindow
            MainPage = new AppShell();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {

            var window = base.CreateWindow(activationState); 
            
            window.Width = 400;
            window.Height = 600;
            return window;
        }
    }
}