Feature: Match Management
    As a league administrator
    I want to record and manage match results
    So that I can maintain accurate league records

Scenario: Record a valid match successfully
    Given the league API is running
    And two active test players exist
    When I record a valid match between them
    Then the response status code should be 201
    And the match should be returned with the correct details

Scenario: Record a valid forfeit match
    Given the league API is running
    And two active test players exist
    When I record a forfeit match where player one forfeits
    Then the response status code should be 201
    And the winner score should equal their race

Scenario: Cannot record a match where a player plays themselves
    Given the league API is running
    And two active test players exist
    When I record a match where player one plays themselves
    Then the response status code should be 400

Scenario: Cannot record a match with a non-existent player one
    Given the league API is running
    And two active test players exist
    When I record a match with player one ID 99999
    Then the response status code should be 400

Scenario: Cannot record a match with a non-existent player two
    Given the league API is running
    And two active test players exist
    When I record a match with player two ID 99999
    Then the response status code should be 400

Scenario: Cannot record a match with an inactive player one
    Given the league API is running
    And two active test players exist
    And player one is inactive
    When I record a valid match between them
    Then the response status code should be 400

Scenario: Cannot record a match with an inactive player two
    Given the league API is running
    And two active test players exist
    And player two is inactive
    When I record a valid match between them
    Then the response status code should be 400

Scenario: Cannot record a match where winner score does not equal their race
    Given the league API is running
    And two active test players exist
    When I record a match where the winner score does not equal their race
    Then the response status code should be 400

Scenario: Cannot record a match where loser score equals their race
    Given the league API is running
    And two active test players exist
    When I record a match where the loser score equals their race
    Then the response status code should be 400

Scenario: Cannot record a match with an invalid winner
    Given the league API is running
    And two active test players exist
    When I record a match with winner ID 99999
    Then the response status code should be 400

Scenario: Cannot record a forfeit with an invalid forfeiting player
    Given the league API is running
    And two active test players exist
    When I record a forfeit match with forfeiting player ID 99999
    Then the response status code should be 400

Scenario: Retrieve all matches
    Given the league API is running
    And two active test players exist
    And a valid match has been recorded between them
    When I request all matches
    Then the list response status code should be 200
    And the match should appear in the results

Scenario: Retrieve a match by ID
    Given the league API is running
    And two active test players exist
    And a valid match has been recorded between them
    When I request the match by its ID
    Then the response status code should be 200
    And the match should be returned with the correct details

Scenario: Cannot retrieve a match that does not exist
    Given the league API is running
    When I request match with ID 99999
    Then the response status code should be 404

Scenario: Delete a match successfully
    Given the league API is running
    And two active test players exist
    And a valid match has been recorded between them
    When I delete the match
    Then the response status code should be 204

Scenario: Cannot delete a match that does not exist
    Given the league API is running
    When I delete match with ID 99999
    Then the response status code should be 404