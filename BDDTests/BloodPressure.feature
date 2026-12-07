Feature: Blood Pressure calculations

Scenario: Successful value on high bp entry
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Answer should be High

Scenario: Successful value on pre-high bp entry
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Answer should be Pre-High   

Scenario: Successful value on ideal bp entry
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Answer should be Ideal   

Scenario: Successful value on low bp entry
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Answer should be Low
    
Scenario: Successful error message on invalid high range
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    Then Error message should be displayed
   
Scenario: Successful value on low bp entry frontend
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    Then Error message should be displayed
    
Scenario: Successful error message when Dis value is higher
    Given User is in the home page
    And User enters "" for Sys and "" for Dia
    When User clicks submit
    Then Error message should be displayed