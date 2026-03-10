using Owin;
using Microsoft.Owin;
using Microsoft.AspNet.SignalR;

[assembly: OwinStartup(typeof(Annytab.Television.Startup))]
namespace Annytab.Television
{
    /// <summary>
    /// This class handles the start of hubs
    /// </summary>
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Any connection or hub wire up and configuration should go here
            app.MapSignalR();

        } // End of the Configuration method

    } // End of the class

} // End of the namespace