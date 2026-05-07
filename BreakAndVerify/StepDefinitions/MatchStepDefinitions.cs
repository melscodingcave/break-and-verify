using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TechTalk.SpecFlow;
using NUnit.Framework;

namespace BreakAndVerify.StepDefinitions
{
    [Binding]
    public class MatchStepDefinitions
    {
        private readonly HttpClient _client;
        private readonly ScenarioContext _scenarioContext;

        public MatchStepDefinitions(HttpClient client, ScenarioContext scenarioContext)
        {
            _client = client;
            _scenarioContext = scenarioContext;
        }

        [Given(@"two active test players exist")]
        public async Task GivenTwoActiveTestPlayersExist()
        {
            // Create player one
            var emailOne = $"matchtest1_{Guid.NewGuid()}@leaguetest.com";
            var payloadOne = new
            {
                firstName = "Match",
                lastName = "PlayerOne",
                email = emailOne,
                fargoRate = 450
            };
            var responseOne = await _client.PostAsJsonAsync("/api/players", payloadOne);
            Assert.That(responseOne.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            var playerOne = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                await responseOne.Content.ReadAsStringAsync());
            _scenarioContext["PlayerOneId"] = playerOne!["id"].GetInt32();

            // Create player two
            var emailTwo = $"matchtest2_{Guid.NewGuid()}@leaguetest.com";
            var payloadTwo = new
            {
                firstName = "Match",
                lastName = "PlayerTwo",
                email = emailTwo,
                fargoRate = 500
            };
            var responseTwo = await _client.PostAsJsonAsync("/api/players", payloadTwo);
            Assert.That(responseTwo.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            var playerTwo = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                await responseTwo.Content.ReadAsStringAsync());
            _scenarioContext["PlayerTwoId"] = playerTwo!["id"].GetInt32();
        }

        [Given(@"a valid match has been recorded between them")]
        public async Task GivenAValidMatchHasBeenRecordedBetweenThem()
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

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
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            var match = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                await response.Content.ReadAsStringAsync());
            _scenarioContext["MatchId"] = match!["id"].GetInt32();
        }

        [Given(@"player one is inactive")]
        public async Task GivenPlayerOneIsInactive()
        {
            var id = (int)_scenarioContext["PlayerOneId"];
            var payload = new { isActive = false };
            await _client.PutAsJsonAsync($"/api/players/{id}", payload);
        }

        [Given(@"player two is inactive")]
        public async Task GivenPlayerTwoIsInactive()
        {
            var id = (int)_scenarioContext["PlayerTwoId"];
            var payload = new { isActive = false };
            await _client.PutAsJsonAsync($"/api/players/{id}", payload);
        }

        [When(@"I record a valid match between them")]
        public async Task WhenIRecordAValidMatchBetweenThem()
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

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
            _scenarioContext["Response"] = response;

            if (response.IsSuccessStatusCode)
            {
                var match = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                    await response.Content.ReadAsStringAsync());
                _scenarioContext["MatchId"] = match!["id"].GetInt32();
            }
        }

        [When(@"I record a forfeit match where player one forfeits")]
        public async Task WhenIRecordAForfeitMatchWherePlayerOneForfeits()
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            var payload = new
            {
                playerOneId = playerOneId,
                playerTwoId = playerTwoId,
                winnerId = playerTwoId,
                playerOneScore = 0,
                playerTwoScore = 0,
                playerOneRace = 5,
                playerTwoRace = 7,
                gameType = 0,
                forfeitingPlayerId = playerOneId
            };

            var response = await _client.PostAsJsonAsync("/api/matches", payload);
            _scenarioContext["Response"] = response;
            _scenarioContext["ExpectedWinnerRace"] = 7;

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                _scenarioContext["MatchContent"] = content;
            }
        }

        [When(@"I record a match where player one plays themselves")]
        public async Task WhenIRecordAMatchWherePlayerOnePlaysThemselves()
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];

            var payload = new
            {
                playerOneId = playerOneId,
                playerTwoId = playerOneId,
                winnerId = playerOneId,
                playerOneScore = 5,
                playerTwoScore = 3,
                playerOneRace = 5,
                playerTwoRace = 7,
                gameType = 0
            };

            var response = await _client.PostAsJsonAsync("/api/matches", payload);
            _scenarioContext["Response"] = response;
        }

        [When(@"I record a match with player one ID (.*)")]
        public async Task WhenIRecordAMatchWithPlayerOneID(int playerOneId)
        {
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
            _scenarioContext["Response"] = response;
        }

        [When(@"I record a match with player two ID (.*)")]
        public async Task WhenIRecordAMatchWithPlayerTwoID(int playerTwoId)
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];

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
            _scenarioContext["Response"] = response;
        }

        [When(@"I record a match where the winner score does not equal their race")]
        public async Task WhenIRecordAMatchWhereTheWinnerScoreDoesNotEqualTheirRace()
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            var payload = new
            {
                playerOneId = playerOneId,
                playerTwoId = playerTwoId,
                winnerId = playerOneId,
                playerOneScore = 3,
                playerTwoScore = 3,
                playerOneRace = 5,
                playerTwoRace = 7,
                gameType = 0
            };

            var response = await _client.PostAsJsonAsync("/api/matches", payload);
            _scenarioContext["Response"] = response;
        }

        [When(@"I record a match where the loser score equals their race")]
        public async Task WhenIRecordAMatchWhereTheLoserScoreEqualsTheirRace()
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            var payload = new
            {
                playerOneId = playerOneId,
                playerTwoId = playerTwoId,
                winnerId = playerOneId,
                playerOneScore = 5,
                playerTwoScore = 7,
                playerOneRace = 5,
                playerTwoRace = 7,
                gameType = 0
            };

            var response = await _client.PostAsJsonAsync("/api/matches", payload);
            _scenarioContext["Response"] = response;
        }

        [When(@"I record a match with winner ID (.*)")]
        public async Task WhenIRecordAMatchWithWinnerID(int winnerId)
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            var payload = new
            {
                playerOneId = playerOneId,
                playerTwoId = playerTwoId,
                winnerId = winnerId,
                playerOneScore = 5,
                playerTwoScore = 3,
                playerOneRace = 5,
                playerTwoRace = 7,
                gameType = 0
            };

            var response = await _client.PostAsJsonAsync("/api/matches", payload);
            _scenarioContext["Response"] = response;
        }

        [When(@"I record a forfeit match with forfeiting player ID (.*)")]
        public async Task WhenIRecordAForfeitMatchWithForfeitingPlayerID(int forfeitingPlayerId)
        {
            var playerOneId = (int)_scenarioContext["PlayerOneId"];
            var playerTwoId = (int)_scenarioContext["PlayerTwoId"];

            var payload = new
            {
                playerOneId = playerOneId,
                playerTwoId = playerTwoId,
                winnerId = playerTwoId,
                playerOneScore = 0,
                playerTwoScore = 0,
                playerOneRace = 5,
                playerTwoRace = 7,
                gameType = 0,
                forfeitingPlayerId = forfeitingPlayerId
            };

            var response = await _client.PostAsJsonAsync("/api/matches", payload);
            _scenarioContext["Response"] = response;
        }

        [When(@"I request all matches")]
        public async Task WhenIRequestAllMatches()
        {
            var response = await _client.GetAsync("/api/matches");
            _scenarioContext["ListResponse"] = response;
        }

        [When(@"I request the match by its ID")]
        public async Task WhenIRequestTheMatchByItsID()
        {
            var id = (int)_scenarioContext["MatchId"];
            var response = await _client.GetAsync($"/api/matches/{id}");
            _scenarioContext["Response"] = response;
        }

        [When(@"I request match with ID (.*)")]
        public async Task WhenIRequestMatchWithID(int id)
        {
            var response = await _client.GetAsync($"/api/matches/{id}");
            _scenarioContext["Response"] = response;
        }

        [When(@"I delete the match")]
        public async Task WhenIDeleteTheMatch()
        {
            var id = (int)_scenarioContext["MatchId"];
            var response = await _client.DeleteAsync($"/api/matches/{id}");
            _scenarioContext["Response"] = response;
        }

        [When(@"I delete match with ID (.*)")]
        public async Task WhenIDeleteMatchWithID(int id)
        {
            var response = await _client.DeleteAsync($"/api/matches/{id}");
            _scenarioContext["Response"] = response;
        }

        [Then(@"the match should be returned with the correct details")]
        public async Task ThenTheMatchShouldBeReturnedWithCorrectDetails()
        {
            var response = (HttpResponseMessage)_scenarioContext["Response"];
            var content = await response.Content.ReadAsStringAsync();
            var match = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content);
            Assert.That(match, Is.Not.Null);
            Assert.That(match!.ContainsKey("id"), Is.True);
            Assert.That(match.ContainsKey("playerOneName"), Is.True);
            Assert.That(match.ContainsKey("playerTwoName"), Is.True);
        }

        [Then(@"the match should appear in the results")]
        public async Task ThenTheMatchShouldAppearInTheResults()
        {
            var response = (HttpResponseMessage)_scenarioContext["ListResponse"];
            var content = await response.Content.ReadAsStringAsync();
            var matchId = (int)_scenarioContext["MatchId"];
            Assert.That(content, Does.Contain(matchId.ToString()));
        }

        [Then(@"the winner score should equal their race")]
        public void ThenTheWinnerScoreShouldEqualTheirRace()
        {
            var content = _scenarioContext["MatchContent"].ToString();
            var match = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content);
            var playerTwoScore = match!["playerTwoScore"].GetInt32();
            var expectedRace = (int)_scenarioContext["ExpectedWinnerRace"];
            Assert.That(playerTwoScore, Is.EqualTo(expectedRace));
        }
    }
}