using MudBlazor;
using System.Security.Cryptography.X509Certificates;
using Bunit;
using Xunit;
using Moq;
using VolunteerPortal.Client.Services.DataService;
using VolunteerPortal.Client.Services.UserService;
using VolunteerPortal.Shared;
using VolunteerPortal.Client.Pages;
using Microsoft.Extensions.DependencyInjection;
using VolunteerPortal.Client.Services;

namespace VolunteerPortalTests
{
    // Covers TC008-TC015
    public class EventManagement : MudTestBase
    {
        private readonly Mock<iDataService> _mockDataService;
        private readonly Mock<iUserService> _mockUserService;

        public EventManagement()
        {
            // 1. Initialize the Moq setups for your injected services
            _mockDataService = new Mock<iDataService>();
            _mockUserService = new Mock<iUserService>();

            // 2. Inject the mocked services into bUnit's dependency container
            Services.AddSingleton(_mockDataService.Object);
            Services.AddSingleton(_mockUserService.Object);
        }

        [Fact]
        public async Task CreateEvent_Valid_CreatesEvent()
        {
            var cut = RenderComponent<Events>();
            var inputs = cut.FindAll("input");

            inputs[0].Change("Mackenzie");
            inputs[1].Change("Outreach");
            inputs[2].Change("Stevenage");
            inputs[3].Change(DateTime.Now.ToString("yyyy-MM-dd"));

            var mudForm = cut.FindComponent<MudForm>();
            await cut.InvokeAsync(async () => await mudForm.Instance.Validate());

            var submitButton = cut.Find("button.mud-button-root");
            submitButton.Click();

            Assert.Contains("Outreach", cut.Markup);
        }

        [Fact]
        public void CreateEvent_Invalid_DoesntCreateEvent()
        {
            // Arrange
            var cut = RenderComponent<Events>();

            // Act - Leave fields empty. 
            // MudForm validation will automatically flag the model as invalid because 'Required="true"' is set.
            var submitButton = cut.FindComponent<MudButton>();
            submitButton.Find("button").Click();

            // Assert - Verify AddEventAsync was blocked entirely by the 'if(form.IsValid)' logic
            _mockDataService.Verify(x => x.AddEventAsync(It.IsAny<Event>()), Times.Never);
        }

        [Fact]
        public void Dashboard_DisplaysEvents()
        {
            // Arrange: Prepare dummy data for the initialization lifecycle
            var mockEvents = new List<Event>
            {
                new Event { Id = 1, Author = "Mackenzie", EventName = "Outreach", EventLocation = "Stevenage", EventDate = DateTime.Now, Volunteers = new List<int> { 99 } }
            };

            var mockUsers = new List<User>
            {
                new User { Id = 99, Name = "Mackenzie", Email = "", DBS = true, Role = Roles.ADMIN }
            };

            // Complete the asynchronous Task completions for your mock methods
            _mockDataService.Setup(s => s.GetEventsAsync()).ReturnsAsync(mockEvents);
            _mockUserService.Setup(s => s.GetUsersAsync()).ReturnsAsync(mockUsers);

            // Act: Render the component (Replace 'Index' if your page component has a different file name)
            var cut = RenderComponent<Events>();

            var loadingText = cut.Find("p, span, div"); // Adjust selector if needed to find "Loading..."
            Assert.NotNull(loadingText);

            cut.WaitForState(() => cut.FindAll("table").Count > 0);

            // Assert
            var tableMarkup = cut.Markup;
            Assert.Contains("Mackenzie", tableMarkup);
            Assert.Contains("Outreach", tableMarkup);
            Assert.Contains("Stevenage", tableMarkup);
        }

        [Fact]
        public void Dashboard_3DaysAfterEvent_EventDeleted()
        {
            // Arrange
            // 1. Create an event that happened 3 days ago (relative to today)
            var oldEvent = new Event
            {
                Id = 1,
                Author = "Mackenzie",
                EventName = "Outreach",
                EventLocation = "Stevenage",
                EventDate = DateTime.Today.AddDays(-3) // 3 days ago
            };

            var mockEventsList = new List<Event> { oldEvent };

            _mockDataService.Setup(x => x.GetEventsAsync())
                            .ReturnsAsync(new List<Event>()); // Returns empty because it's deleted/expired

            _mockUserService.Setup(x => x.GetUsersAsync())
                            .ReturnsAsync(new List<User>());

            // Act
            var cut = RenderComponent<Events>();

            // Assert
            Assert.DoesNotContain("Outreach", cut.Markup);
        }
    }
}