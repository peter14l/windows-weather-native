using System;
using System.IO;
using System.Threading;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace WindowsWeather;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            File.WriteAllText("F:\\Weather\\startup.log", $"Starting Program at {DateTime.Now}\n");
            WinRT.ComWrappersSupport.InitializeComWrappers();
            
            Application.Start((p) =>
            {
                try
                {
                    File.AppendAllText("F:\\Weather\\startup.log", $"Application.Start callback invoked at {DateTime.Now}\n");
                    var context = new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread());
                    SynchronizationContext.SetSynchronizationContext(context);
                    _ = new App();
                }
                catch (Exception ex)
                {
                    File.AppendAllText("F:\\Weather\\startup.log", $"Exception in App ctor: {ex}\n");
                }
            });
        }
        catch (Exception ex)
        {
            File.AppendAllText("F:\\Weather\\startup.log", $"Fatal exception in Main: {ex}\n");
        }
    }
}
