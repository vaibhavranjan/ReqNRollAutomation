@Smoke
@Regression
Feature: LoginPage

A short summary of the feature

@Smoke
Scenario: Login Test
	Given User is on login page
	When User enters username
	And user enters the password
	And User clicks on the login button
	Then I verify user is on dashboard page
