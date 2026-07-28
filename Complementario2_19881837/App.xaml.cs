using Microsoft.Extensions.DependencyInjection;

namespace Complementario2_19881837
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Area());
        }
    }
}