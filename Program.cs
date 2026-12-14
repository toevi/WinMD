using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace WinMD;

class Program
{
    [global::System.STAThread]
    static void Main(string[] args)
    {
        WinRT.ComWrappersSupport.InitializeComWrappers();

        Application.Start(p =>
        {
            var ctx = new DispatcherQueueSynchronizationContext(
                DispatcherQueue.GetForCurrentThread());
            // Wrapped so an exception in an async continuation is logged before WinUI ends the process.
            System.Threading.SynchronizationContext.SetSynchronizationContext(
                new WinMD.Platforms.Windows.LoggingSynchronizationContext(ctx));
            _ = new App();
        });
    }
}
