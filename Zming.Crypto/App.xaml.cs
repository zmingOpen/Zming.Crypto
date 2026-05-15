using System.Configuration;
using System.Data;
using System.Windows;

namespace Zming.Crypto
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Application.Current.StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
        }
    }

}
