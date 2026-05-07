Feature: Player Management
    As a league administrator
    I want to manage players
    So that I can maintain an accurate league roster

Scenario: Register a new player successfully
    Given the league API is running
    When I register a new test player
    Then the response status code should be 201
    And the player should be returned with the correct details

Scenario: Cannot register a player with a duplicate email
    Given the league API is running
    And a test player has already been registered
    When I register another player with the same email
    Then the response status code should be 409

Scenario: Cannot register a player with an invalid email
    Given the league API is running
    When I register a player with an invalid email
    Then the response status code should be 400

Scenario: Retrieve an existing player by ID
    Given the league API is running
    And a test player has already been registered
    When I request the player by their ID
    Then the response status code should be 200
    And the player should be returned with the correct details

Scenario: Cannot retrieve a player that does not exist
    Given the league API is running
    When I request player with ID 99999
    Then the response status code should be 404

Scenario: Soft delete a player
    Given the league API is running
    And a test player has already been registered
    When I delete the player
    Then the response status code should be 204

Scenario: Active players list excludes inactive players
    Given the league API is running
    And a test player has already been registered
    And a second test player has already been registered
    When I delete the first player
    And I request all active players
    Then the list response status code should be 200
    And the deleted player should not appear in the results
    And the second player should appear in the results

Scenario: All players list includes inactive players
    Given the league API is running
    And a test player has already been registered
    When I delete the player
    And I request all players including inactive
    Then the list response status code should be 200
    And the deleted player should appear in the results