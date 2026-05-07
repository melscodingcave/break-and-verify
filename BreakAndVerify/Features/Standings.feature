Feature: Standings
    As a league administrator
    I want to view computed league standings
    So that I can track player performance accurately

Scenario: Get standings returns successfully
    Given the league API is running
    And two active test players exist
    When I request the standings
    Then the list response status code should be 200
    And the standings should not be empty

Scenario: Player with more wins ranks higher
    Given the league API is running
    And two active test players exist
    And player one has won two matches against player two
    When I request the standings
    Then the list response status code should be 200
    And player one should rank above player two

Scenario: Win percentage is calculated correctly
    Given the league API is running
    And two active test players exist
    And player one has won two matches against player two
    And player two has won one match against player one
    When I request the standings
    Then the list response status code should be 200
    And player one win percentage should be 66.67
    And player two win percentage should be 33.33

Scenario: Inactive player does not appear in standings
    Given the league API is running
    And two active test players exist
    And player one is inactive
    When I request the standings
    Then the list response status code should be 200
    And player one should not appear in the standings

Scenario: Player with no matches appears in standings
    Given the league API is running
    And two active test players exist
    When I request the standings
    Then the list response status code should be 200
    And both players should appear in the standings

Scenario: Current win streak is calculated correctly
    Given the league API is running
    And two active test players exist
    And player one has won two matches against player two
    When I request the standings
    Then the list response status code should be 200
    And player one streak should be W2

Scenario: Current loss streak is calculated correctly
    Given the league API is running
    And two active test players exist
    And player one has won two matches against player two
    When I request the standings
    Then the list response status code should be 200
    And player two streak should be L2

Scenario: Tiebreaker sorts by last name alphabetically
    Given the league API is running
    And two active test players exist with different last names
    And each player has won one match
    When I request the standings
    Then the list response status code should be 200
    And the player with the earlier last name should rank first