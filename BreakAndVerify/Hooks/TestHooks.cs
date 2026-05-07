using BoDi;
using TechTalk.SpecFlow;

namespace BreakAndVerify.Hooks
{
    [Binding]
    public class TestHooks
    {
        private readonly IObjectContainer _container;
        private readonly ScenarioContext _scenarioContext;

        public TestHooks(IObjectContainer container, ScenarioContext scenarioContext)
        {
            _container = container;
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:8080")
            };
            _container.RegisterInstanceAs(client);
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            var client = _container.Resolve<HttpClient>();

            // Soft delete first test player if one was created
            if (_scenarioContext.ContainsKey("PlayerId"))
            {
                var id = _scenarioContext["PlayerId"];
                await client.DeleteAsync($"/api/players/{id}");
            }

            // Soft delete second test player if one was created
            if (_scenarioContext.ContainsKey("SecondPlayerId"))
            {
                var id = _scenarioContext["SecondPlayerId"];
                await client.DeleteAsync($"/api/players/{id}");
            }

            // Clean up match test players
            if (_scenarioContext.ContainsKey("PlayerOneId"))
            {
                var id = _scenarioContext["PlayerOneId"];
                await client.DeleteAsync($"/api/players/{id}");
            }

            if (_scenarioContext.ContainsKey("PlayerTwoId"))
            {
                var id = _scenarioContext["PlayerTwoId"];
                await client.DeleteAsync($"/api/players/{id}");
            }

            client.Dispose();
        }
    }
}