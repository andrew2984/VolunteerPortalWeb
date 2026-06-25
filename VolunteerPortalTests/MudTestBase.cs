using Bunit;
using MudBlazor.Services;

namespace VolunteerPortalTests
{
    public class MudTestBase : TestContext
    {
        public MudTestBase()
        {
            Services.AddMudServices();
            JSInterop.Mode = JSRuntimeMode.Loose;
        }
    }
}
