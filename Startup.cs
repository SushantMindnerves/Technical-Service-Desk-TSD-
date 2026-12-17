using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(TSD.Startup))]
namespace TSD
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            //ConfigureAuth(app);
        }
    }
}
