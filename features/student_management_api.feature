@student-management @STUD-2
Feature: Student management through the REST API
  As an API consumer or system operator
  I want student records to be created, viewed, updated, deleted, and persisted
  So that student data can be managed without SQL Server

  @STUD-3 @positive
  Scenario: Create and persist a valid student record
    Given the student store is available
    And no student exists with StudentID "S1001"
    When the client submits a create request with StudentID "S1001", Name "Alex Morgan", Email "alex.morgan@example.com", and Class "10A"
    Then the API returns a successful response
    And the response contains StudentID "S1001", Name "Alex Morgan", Email "alex.morgan@example.com", and Class "10A"
    And the student record is persisted

  @STUD-3 @negative @validation
  Scenario Outline: Reject a create request with a missing or invalid required field
    Given the student store is available
    When the client submits a create request with StudentID "<student_id>", Name "<name>", Email "<email>", and Class "<class>"
    Then the API returns a client validation error
    And the student record is not persisted

    Examples:
      | student_id | name        | email                 | class |
      |            | Alex Morgan | alex@example.com      | 10A   |
      | S1002      |             | alex@example.com      | 10A   |
      | S1003      | Alex Morgan | not-an-email          | 10A   |
      | S1004      | Alex Morgan | alex@example.com      |       |

  @STUD-3 @negative @duplicate
  Scenario: Reject creation of a duplicate StudentID
    Given a student exists with StudentID "S1001"
    When the client submits a create request with StudentID "S1001", Name "Another Student", Email "another@example.com", and Class "10B"
    Then the API rejects the request without creating a duplicate
    And the original student record remains unchanged

  @STUD-4 @positive
  Scenario: Retrieve the student collection
    Given persisted students exist
    When the client requests the student collection
    Then the API returns the student records
    And each returned record contains StudentID, Name, Email, and Class

  @STUD-4 @positive
  Scenario: Retrieve an existing student by StudentID
    Given a student exists with StudentID "S1001"
    When the client requests student "S1001"
    Then the API returns the matching student record

  @STUD-4 @negative
  Scenario: Return not found for an unknown StudentID
    Given no student exists with StudentID "UNKNOWN"
    When the client requests student "UNKNOWN"
    Then the API returns a not-found response

  @STUD-5 @positive
  Scenario: Update an existing student with valid data
    Given a student exists with StudentID "S1001", Name "Alex Morgan", Email "alex@example.com", and Class "10A"
    When the client submits an update request for "S1001" with Name "Alex Morgan", Email "alex.morgan@example.com", and Class "10B"
    Then the API persists the changes
    And the API returns the updated student record

  @STUD-5 @negative
  Scenario: Return not found when updating an unknown StudentID
    Given no student exists with StudentID "UNKNOWN"
    When the client submits an update request for "UNKNOWN" with valid student data
    Then the API returns a not-found response
    And no student data is changed

  @STUD-5 @negative @validation
  Scenario: Reject invalid update data and preserve the prior record
    Given a student exists with StudentID "S1001", Name "Alex Morgan", Email "alex@example.com", and Class "10A"
    When the client submits an update request for "S1001" with invalid student data
    Then the API returns a validation error
    And the prior student record is preserved

  @STUD-6 @positive
  Scenario: Delete an existing student
    Given a student exists with StudentID "S1001"
    When the client submits a delete request for "S1001"
    Then the API returns a successful response
    And the student record is removed from persistence

  @STUD-6 @negative
  Scenario: Return not found when deleting an unknown StudentID
    Given no student exists with StudentID "UNKNOWN"
    When the client submits a delete request for "UNKNOWN"
    Then the API returns a not-found response

  @STUD-6 @positive
  Scenario: Exclude a deleted student from the collection
    Given a student exists with StudentID "S1001"
    And the student has been deleted
    When the client requests the student collection
    Then the collection does not contain StudentID "S1001"

  @STUD-7 @positive
  Scenario: Store successful create or update data in the JSON file
    Given the API is configured to use a JSON file for student persistence
    When a student create or update operation succeeds
    Then the JSON file contains the current student data

  @STUD-7 @positive
  Scenario: Load students from an existing valid JSON file
    Given the API starts with an existing valid JSON file containing student records
    When the client requests the student collection
    Then the API returns the records loaded from the JSON file

  @STUD-7 @edge
  Scenario: Handle an absent JSON file without using SQL Server
    Given the configured JSON file is absent
    When the API starts or receives a student request
    Then the system handles the absent file without using SQL Server
    And the system follows the defined empty-store behavior

  @STUD-7 @concurrency
  Scenario: Preserve completed operations during concurrent CRUD persistence
    Given concurrent CRUD operations are in progress
    When the operations are persisted
    Then the JSON file remains valid JSON
    And no completed operation is lost
