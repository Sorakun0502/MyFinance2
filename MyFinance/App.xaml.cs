using System.Globalization;
using System.Threading;
using System.Windows;

namespace MyFinance
{
	/// <summary>
	/// Interaktionslogik für "App.xaml"
	/// </summary>
	public partial class App : Application
	{
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            CultureInfo germanCulture = new CultureInfo("de-DE");
            Thread.CurrentThread.CurrentCulture = germanCulture;
            Thread.CurrentThread.CurrentUICulture = germanCulture;
            CultureInfo.DefaultThreadCurrentCulture = germanCulture;
            CultureInfo.DefaultThreadCurrentUICulture = germanCulture;
        }
    }
}
