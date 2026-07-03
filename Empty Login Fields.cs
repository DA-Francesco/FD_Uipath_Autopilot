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
    public class Empty_Login_Fields : CodedWorkflow
    {
        [Workflow]
        public void Execute()
        {
            // Code Generation:
            // Open https://acme-test.uipath.com
            // Leave username and password blank
            // Click Login. It is expected to: Validation message should appear for required fields
            var loginScreen = uiAutomation.Open("Log In screen", "Chrome: ACME System 1 - Log In");
            loginScreen.GoToUrl("https://acme-test.uipath.com");
            loginScreen.Click("Login");
        }
    }
}