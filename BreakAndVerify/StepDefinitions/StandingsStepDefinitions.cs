using System.Net.Http.Json;
using System.Text.Json;
using TechTalk.SpecFlow;
#nullable disable

namespace BreakAndVerify.StepDefinitions
{
    [Binding]
    public class StandingsStepDefinitions
    {
        private readonly HttpClient _client;
        private readonly ScenarioContext _scenarioContext;

        public StandingsStepDefinitions(HttpClient client, ScenarioContext scenarioContext)
        {
            _client = client;
            _scenarioContext = scenarioContext;
        }

        [Given(@"player one has won two matches against player two")]
        public async Task GivenPlayerOneHasWonTwoMatchesAgainstPlayerTwo()
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            for (int i = 0; i < 2; i++)
            {
                var payload = new
                {
                    playerOneId = playerOneId,
                    playerTwoId = playerTwoId,
                    winnerId = playerOneId,
                    playerOneScore = 5,
                    playerTwoScore = 3,
                    playerOneRace = 5,
                    playerTwoRace = 7,
                    gameType = 0
                };
                var response = await _client.PostAsJsonAsync("/api/matches", payload);
                Assert.That(response.IsSuccessStatusCode, Is.True);
            }
        }

        [Given(@"player two has won one match against player one")]
        public async Task GivenPlayerTwoHasWonOneMatchAgainstPlayerOne()
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            var payload = new
            {
                playerOneId = playerOneId,
                playerTwoId = playerTwoId,
                winnerId = playerTwoId,
                playerOneScore = 3,
                playerTwoScore = 7,
                playerOneRace = 5,
                playerTwoRace = 7,
                gameType = 0
            };
            var response = await _client.PostAsJsonAsync("/api/matches", payload);
            Assert.That(response.IsSuccessStatusCode, Is.True);
        }

        [Given(@"two active test players exist with different last names")]
        public async Task GivenTwoActiveTestPlayersExistWithDifferentLastNames()
        {
            // Player one — last name "Zebra" should sort last
            var emailOne = $"standingstest1_{Guid.NewGuid()}@leaguetest.com";
            var payloadOne = new
            {
                firstName = "Test",
                lastName = "Zebra",
                email = emailOne,
                fargoRate = 450
            };
            var responseOne = await _client.PostAsJsonAsync("/api/players", payloadOne);
            Assert.That(responseOne.IsSuccessStatusCode, Is.True);
            var playerOne = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                await responseOne.Content.ReadAsStringAsync());
            _scenarioContext["PlayerOneId"] = playerOne!["id"].GetInt32();
            _scenarioContext["PlayerOneLastName"] = "Zebra";

            // Player two — last name "Archer" should sort first
            var emailTwo = $"standingstest2_{Guid.NewGuid()}@leaguetest.com";
            var payloadTwo = new
            {
                firstName = "Test",
                lastName = "Archer",
                email = emailTwo,
                fargoRate = 450
            };
            var responseTwo = await _client.PostAsJsonAsync("/api/players", payloadTwo);
            Assert.That(responseTwo.IsSuccessStatusCode, Is.True);
            var playerTwo = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                await responseTwo.Content.ReadAsStringAsync());
            _scenarioContext["PlayerTwoId"] = playerTwo!["id"].GetInt32();
            _scenarioContext["PlayerTwoLastName"] = "Archer";
        }

        [Given(@"each player has won one match")]
        public async Task GivenEachPlayerHasWonOneMatch()
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            // Player one wins one
            var payloadOne = new
            {
                playerOneId = playerOneId,
                playerTwoId = playerTwoId,
                winnerId = playerOneId,
                playerOneScore = 5,
                playerTwoScore = 3,
                playerOneRace = 5,
                playerTwoRace = 7,
                gameType = 0
            };
            await _client.PostAsJsonAsync("/api/matches", payloadOne);

            // Player two wins one
            var payloadTwo = new
            {
                playerOneId = playerOneId,
                playerTwoId = playerTwoId,
                winnerId = playerTwoId,
                playerOneScore = 3,
                playerTwoScore = 7,
                playerOneRace = 5,
                playerTwoRace = 7,
                gameType = 0
            };
            await _client.PostAsJsonAsync("/api/matches", payloadTwo);
        }

        [When(@"I request the standings")]
        public async Task WhenIRequestTheStandings()
        {
            var response = await _client.GetAsync("/api/standings");
            _scenarioContext["ListResponse"] = response;

            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["StandingsContent"] = content;
        }

        [Then(@"the standings should not be empty")]
        public void ThenTheStandingsShouldNotBeEmpty()
        {
            var content = _scenarioContext["StandingsContent"].ToString();
            var standings = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(content);
            Assert.That(standings, Is.Not.Null);
            Assert.That(standings!.Count, Is.GreaterThan(0));
        }

        [Then(@"player one should rank above player two")]
        public void ThenPlayerOneShouldRankAbovePlayerTwo()
        {
            var content = _scenarioContext["StandingsContent"].ToString();
            var standings = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(content);

            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            var playerOneIndex = standings!.FindIndex(s => s["playerId"].GetInt32() == playerOneId);
            var playerTwoIndex = standings.FindIndex(s => s["playerId"].GetInt32() == playerTwoId);

            Assert.That(playerOneIndex, Is.LessThan(playerTwoIndex));
        }

        [Then(@"player one win percentage should be (.*)")]
        public void ThenPlayerOneWinPercentageShouldBe(decimal expected)
        {
            var content = _scenarioContext["StandingsContent"].ToString();
            var standings = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(content);
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var standing = standings!.First(s => s["playerId"].GetInt32() == playerOneId);
            var winPct = standing["winPercentage"].GetDecimal();
            Assert.That(winPct, Is.EqualTo(expected));
        }

        [Then(@"player two win percentage should be (.*)")]
        public void ThenPlayerTwoWinPercentageShouldBe(decimal expected)
        {
            var content = _scenarioContext["StandingsContent"].ToString();
            var standings = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(content);
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];
            var standing = standings!.First(s => s["playerId"].GetInt32() == playerTwoId);
            var winPct = standing["winPercentage"].GetDecimal();
            Assert.That(winPct, Is.EqualTo(expected));
        }

        [Then(@"player one should not appear in the standings")]
        public void ThenPlayerOneShouldNotAppearInTheStandings()
        {
            var content = _scenarioContext["StandingsContent"].ToString();
            var standings = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(content);
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var exists = standings!.Any(s => s["playerId"].GetInt32() == playerOneId);
            Assert.That(exists, Is.False);
        }

        [Then(@"both players should appear in the standings")]
        public void ThenBothPlayersShouldAppearInTheStandings()
        {
            var content = _scenarioContext["StandingsContent"].ToString();
            var standings = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(content);
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];
            Assert.That(standings!.Any(s => s["playerId"].GetInt32() == playerOneId), Is.True);
            Assert.That(standings.Any(s => s["playerId"].GetInt32() == playerTwoId), Is.True);
        }

        [Then(@"player one streak should be W2")]
        public void ThenPlayerOneStreakShouldBeW2()
        {
            var content = _scenarioContext["StandingsContent"].ToString();
            var standings = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(content);
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var standing = standings!.First(s => s["playerId"].GetInt32() == playerOneId);
            Assert.That(standing["streakDescription"].GetString(), Is.EqualTo("W2"));
        }

        [Then(@"player two streak should be L2")]
        public void ThenPlayerTwoStreakShouldBeL2()
        {
            var content = _scenarioContext["StandingsContent"].ToString();
            var standings = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(content);
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];
            var standing = standings!.First(s => s["playerId"].GetInt32() == playerTwoId);
            Assert.That(standing["streakDescription"].GetString(), Is.EqualTo("L2"));
        }

        [Then(@"the player with the earlier last name should rank first")]
        public void ThenThePlayerWithTheEarlierLastNameShouldRankFirst()
        {
            var content = _scenarioContext["StandingsContent"].ToString();
            var standings = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(content);
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            var playerOneIndex = standings!.FindIndex(s => s["playerId"].GetInt32() == playerOneId);
            var playerTwoIndex = standings.FindIndex(s => s["playerId"].GetInt32() == playerTwoId);

            // Player two has last name "Archer" which sorts before "Zebra"
            Assert.That(playerTwoIndex, Is.LessThan(playerOneIndex));
        }
    }
}