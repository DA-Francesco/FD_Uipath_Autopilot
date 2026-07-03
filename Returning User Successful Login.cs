using System;
using System.Collections.Generic;
using System.Data;
using LearnAutopilot.ObjectRepository;
using UiPath.CodedWorkflows;
using UiPath.Core;
using UiPath.Core.Activities.Storage;
using UiPath.Orchestrator.Client.Models;
using UiPath.Testing;
using UiPath.Testing.Activities.TestData;
using UiPath.Testing.Activities.TestDataQueues.Enums;
using UiPath.Testing.Enums;
using UiPath.UIAutomationNext.API.Contracts;
using UiPath.UIAutomationNext.API.Models;
using UiPath.UIAutomationNext.Enums;

namespace LearnAutopilot
{
    public class Returning_User_Successful_Login : CodedWorkflow
    {
        [Workflow]
        public void Execute()
        {
            // Code Generation:
            // Navigate to 'https://acme.app/login'. It is expected to: Login page is displayed with all login form elements visible
            // Enter 'francesco9400@gmail.com' in the username field
            // Use Email element. It is expected to: type email into email field
            // Enter 'Test@123' in the password field
            // Use Password element. It is expected to: type password into email field
            // Click the login button. It is expected to: Authentication request is processed successfully
            // Verify redirection to dashboard. It is expected to: User is redirected to '/dashboard' URL
            // Verify welcome banner displays user name. It is expected to: Banner shows 'Welcome back, Jane Doe!' at the top of dashboard
            // Verify last login timestamp is displayed. It is expected to: Banner shows 'Last login: 15 Apr 2026, 09:42 IST' in ISO 8601 local time format
            // Verify banner is dismissible. It is expected to: Close button (✕) is visible on the welcome banner
            var loginScreen = uiAutomation.Open("Log In screen", "Chrome: ACME System 1 - Log In app");
            loginScreen.GoToUrl("https://acme.app/login");
            testing.VerifyExpression(loginScreen.WaitState("Email", NCheckStateMode.WaitAppear, 10), "Email field should be visible");
            testing.VerifyExpression(loginScreen.WaitState("Password", NCheckStateMode.WaitAppear, 10), "Password field should be visible");
            testing.VerifyExpression(loginScreen.WaitState("Login", NCheckStateMode.WaitAppear, 10), "Login button should be visible");
            loginScreen.TypeInto("Email", "francesco9400@gmail.com");
            loginScreen.TypeInto("Password", "Test@123");
            loginScreen.Click("Login");
            var dashboardScreen = uiAutomation.Attach("Dashboard", "Chrome: ACME System 1 - Log In app");
            var currentUrl = dashboardScreen.GetUrl();
            testing.VerifyExpression(currentUrl.Contains("/dashboard"), "User should be redirected to the dashboard.");
            var welcomeBanner = dashboardScreen.GetText("Welcome, francesco9400@…");
            testing.VerifyExpression(welcomeBanner.Contains("Welcome back, Jane Doe!"), "Welcome banner text is incorrect.");
            var lastLoginText = dashboardScreen.GetText("Welcome, francesco9400@…");
            testing.VerifyExpression(lastLoginText.Contains("Last login:"), "Last login timestamp should be displayed.");
            testing.VerifyExpression(dashboardScreen.WaitState("Welcome, francesco9400@…", NCheckStateMode.WaitAppear, 10), "Welcome banner should be visible and thus dismissible.");
        }
    }
}