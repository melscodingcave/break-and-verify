using NUnit.Framework;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TechTalk.SpecFlow;

namespace BreakAndVerify.StepDefinitions
{
    [Binding]
    public class PlayerStepDefinitions
    {
        private readonly HttpClient _client;
        private readonly ScenarioContext _scenarioContext;

        public PlayerStepDefinitions(HttpClient client, ScenarioContext scenarioContext)
        {
            _client = client;
            _scenarioContext = scenarioContext;
        }

        [Given(@"the league API is running")]
        public async Task GivenTheLeagueAPIIsRunning()
        {
            var response = await _client.GetAsync("/api/players");
            Assert.That(response.IsSuccessStatusCode, Is.True,
                "API is not running. Make sure Docker is up.");
        }

        [Given(@"a test player has already been registered")]
        public async Task GivenATestPlayerHasAlreadyBeenRegistered()
        {
            var email = $"testplayer_{Guid.NewGuid()}@leaguetest.com";
            var payload = new
            {
                firstName = "Test",
                lastName = "Player",
                email = email,
                fargoRate = 450
            };

            var response = await _client.PostAsJsonAsync("/api/players", payload);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

            var player = await response.Content.ReadFromJsonAsync<Dictionary<string, JsonElement>>();
            _scenarioContext["PlayerId"] = player!["id"].GetInt32();
            _scenarioContext["PlayerEmail"] = email;
        }

        [Given(@"a second test player has already been registered")]
        public async Task GivenASecondTestPlayerHasAlreadyBeenRegistered()
        {
            var email = $"testplayer2_{Guid.NewGuid()}@leaguetest.com";
            var payload = new
            {
                firstName = "Test",
                lastName = "PlayerTwo",
                email = email,
                fargoRate = 500
            };

            var response = await _client.PostAsJsonAsync("/api/players", payload);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

            var player = await response.Content.ReadFromJsonAsync<Dictionary<string, JsonElement>>();
            _scenarioContext["SecondPlayerId"] = player!["id"].GetInt32();
            _scenarioContext["SecondPlayerEmail"] = email;
        }

        [When(@"I register a new test player")]
        public async Task WhenIRegisterANewTestPlayer()
        {
            var email = $"testplayer_{Guid.NewGuid()}@leaguetest.com";
            var payload = new
            {
                firstName = "Test",
                lastName = "Player",
                email = email,
                fargoRate = 450
            };

            var response = await _client.PostAsJsonAsync("/api/players", payload);
            _scenarioContext["Response"] = response;
            _scenarioContext["PlayerEmail"] = email;

            if (response.IsSuccessStatusCode)
            {
                var player = await response.Content.ReadFromJsonAsync<Dictionary<string, JsonElement>>();
                _scenarioContext["PlayerId"] = player!["id"].GetInt32();
            }
        }

        [When(@"I register another player with the same email")]
        public async Task WhenIRegisterAnotherPlayerWithTheSameEmail()
        {
            var email = _scenarioContext["PlayerEmail"].ToString();
            var payload = new
            {
                firstName = "Duplicate",
                lastName = "Player",
                email = email,
                fargoRate = 450
            };

            var response = await _client.PostAsJsonAsync("/api/players", payload);
            _scenarioContext["Response"] = response;
        }

        [When(@"I register a player with an invalid email")]
        public async Task WhenIRegisterAPlayerWithAnInvalidEmail()
        {
            var payload = new
            {
                firstName = "Test",
                lastName = "Player",
                email = "notanemail",
                fargoRate = 450
            };

            var response = await _client.PostAsJsonAsync("/api/players", payload);
            _scenarioContext["Response"] = response;
        }

        [When(@"I request the player by their ID")]
        public async Task WhenIRequestThePlayerByTheirID()
        {
            var id = _scenarioContext["PlayerId"];
            var response = await _client.GetAsync($"/api/players/{id}");
            _scenarioContext["Response"] = response;
        }

        [When(@"I request player with ID (.*)")]
        public async Task WhenIRequestPlayerWithID(int id)
        {
            var response = await _client.GetAsync($"/api/players/{id}");
            _scenarioContext["Response"] = response;
        }

        [When(@"I delete the player")]
        public async Task WhenIDeleteThePlayer()
        {
            var id = _scenarioContext["PlayerId"];
            var response = await _client.DeleteAsync($"/api/players/{id}");
            _scenarioContext["Response"] = response;
        }

        [When(@"I delete the first player")]
        public async Task WhenIDeleteTheFirstPlayer()
        {
            var id = _scenarioContext["PlayerId"];
            var response = await _client.DeleteAsync($"/api/players/{id}");
            _scenarioContext["Response"] = response;
        }

        [When(@"I request all active players")]
        public async Task WhenIRequestAllActivePlayers()
        {
            var response = await _client.GetAsync("/api/players");
            _scenarioContext["ListResponse"] = response;
        }

        [When(@"I request all players including inactive")]
        public async Task WhenIRequestAllPlayersIncludingInactive()
        {
            var response = await _client.GetAsync("/api/players?all=true");
            _scenarioContext["ListResponse"] = response;
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int statusCode)
        {
            var response = (HttpResponseMessage)_scenarioContext["Response"];
            Assert.That((int)response.StatusCode, Is.EqualTo(statusCode));
        }

        [Then(@"the player should be returned with the correct details")]
        public async Task ThenThePlayerShouldBeReturnedWithCorrectDetails()
        {
            var response = (HttpResponseMessage)_scenarioContext["Response"];
            var content = await response.Content.ReadAsStringAsync();
            var player = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content);
            Assert.That(player, Is.Not.Null);
            Assert.That(player!.ContainsKey("id"), Is.True);
            Assert.That(player.ContainsKey("firstName"), Is.True);
            Assert.That(player.ContainsKey("lastName"), Is.True);
        }

        [Then(@"the deleted player should not appear in the results")]
        public async Task ThenTheDeletedPlayerShouldNotAppearInTheResults()
        {
            var response = (HttpResponseMessage)_scenarioContext["ListResponse"];
            var content = await response.Content.ReadAsStringAsync();
            var email = _scenarioContext["PlayerEmail"].ToString();
            Assert.That(content, Does.Not.Contain(email));
        }

        [Then(@"the second player should appear in the results")]
        public async Task ThenTheSecondPlayerShouldAppearInTheResults()
        {
            var response = (HttpResponseMessage)_scenarioContext["ListResponse"];
            var content = await response.Content.ReadAsStringAsync();
            var email = _scenarioContext["SecondPlayerEmail"].ToString();
            Assert.That(content, Does.Contain(email));
        }

        [Then(@"the deleted player should appear in the results")]
        public async Task ThenTheDeletedPlayerShouldAppearInTheResults()
        {
            var response = (HttpResponseMessage)_scenarioContext["ListResponse"];
            var content = await response.Content.ReadAsStringAsync();
            var email = _scenarioContext["PlayerEmail"].ToString();
            Assert.That(content, Does.Contain(email));
        }

        [Then(@"the list response status code should be (.*)")]
        public void ThenTheListResponseStatusCodeShouldBe(int statusCode)
        {
            var response = (HttpResponseMessage)_scenarioContext["ListResponse"];
            Assert.That((int)response.StatusCode, Is.EqualTo(statusCode));
        }
    }
}