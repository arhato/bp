Feature: High Pressure calculations

Scenario: Successful value on high bp entry
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Answer should be High

Feature: Pre-High Pressure calculations

Scenario: Successful value on pre-high bp entry
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Answer should be Pre-High   
    
Feature: Ideal Pressure calculations

Scenario: Successful value on ideal bp entry
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Answer should be Ideal   

Feature: Low Pressure calculations

Scenario: Successful value on low bp entry
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Answer should be Low
    
Feature: Invalid high range

Scenario: Successful error message on invalid high range
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    Then Error message should be displayed
   
Feature: Invalid low range

Scenario: Successful value on low bp entry
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    Then Error message should be displayed
    
Feature: Check if Sys is higher than Dia

Scenario: Successful error message when Dis value is higher
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Error message should be displayed