Feature: Blood pressure category

Scenario Outline: Categorise a valid reading
    Given a systolic reading of <systolic>
    And a diastolic reading of <diastolic>
    When the reading is categorised
    Then the category should be "<category>"

Examples:
    | systolic | diastolic | category |
    |       70 |        40 | Low      |
    |       89 |        59 | Low      |
    |       90 |        60 | Ideal    |
    |      119 |        79 | Ideal    |
    |      120 |        70 | PreHigh  |
    |      110 |        80 | PreHigh  |
    |      140 |        70 | High     |
    |      130 |        90 | High     |
    |      190 |       100 | High     |

Scenario Outline: Reject readings outside the allowed range
    Given a systolic reading of <systolic>
    And a diastolic reading of <diastolic>
    When the reading is validated
    Then the reading should be rejected with the message "<message>"

Examples:
    | systolic | diastolic | message                 |
    |       69 |        50 | Invalid Systolic Value  |
    |      191 |        50 | Invalid Systolic Value  |
    |      120 |        39 | Invalid Diastolic Value |
    |      120 |       101 | Invalid Diastolic Value |

Scenario Outline: Systolic must be higher than diastolic
    Given a systolic reading of <systolic>
    And a diastolic reading of <diastolic>
    When the reading is submitted
    Then the reading should be rejected with the message "Systolic must be greater than Diastolic"

Examples:
    | systolic | diastolic |
    |       80 |        90 |
    |       90 |        90 |

Scenario: Accept a valid reading
    Given a systolic reading of 120
    And a diastolic reading of 80
    When the reading is submitted
    Then the reading should be accepted    
Scenario Outline: Show health advice for a reading
    Given a systolic reading of <systolic>
    And a diastolic reading of <diastolic>
    When the reading is categorised
    Then the advice should be "<advice>"

Examples:
    | systolic | diastolic | advice                                                                                                    |
    |       80 |        50 | Your blood pressure is low. If you feel dizzy or faint, speak to your GP.                                 |
    |      110 |        70 | Your blood pressure is ideal. Keep up a healthy lifestyle.                                                |
    |      130 |        70 | Your blood pressure is slightly raised. Consider reducing salt, exercising regularly and rechecking soon. |
    |      150 |        95 | Your blood pressure is high. Please contact your GP or a healthcare professional.                         |
    
  