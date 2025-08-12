# Simple Automation Framework

A lightweight test automation framework built using **C#**, **NUnit**, **Playwright**, and **SpecFlow**.  
It provides a straightforward setup for writing and executing automated UI tests.

---

## 🛠️ Features

- Built with **Playwright**
- Test execution managed via **NUnit**
- Behavior-driven development (BDD) support using SpecFlow
- Easily configurable via `pw.settings.json`
- Cross-browser testing support

---

## 🚀 Getting Started

Follow the steps below to set up and run tests:

### 1. Clone the Repository

```bash
  https://github.com/JaroslavJanosik/PlaywrightSpecFlowProject.git
```

### 2. Open the Project

Open the `SpecFlowProject.sln` file using a supported IDE such as:

- [Microsoft Visual Studio](https://visualstudio.microsoft.com/)
- [JetBrains Rider](https://www.jetbrains.com/rider/)

### 3. Restore Dependencies

Use your IDE’s built-in tools or run:

```bash
  dotnet restore
```

### 4. Configure Settings

Edit the `pw.settings.json` file to specify the browser for test execution:

```json
{
  "Browser": "chrome"
}
```

Supported values may include `"Chrome"`, `"Firefox"`, or `"Edge"` depending on implementation.

### 5. Build the Solution

Build the solution in your IDE or use:

```bash
  dotnet build
```

### 6. Run the Tests

Use **Test Explorer** in your IDE or run tests via CLI:

```bash
  dotnet test
```

---

## 📁 Project Structure

```
SpecFlowProject/
│
├── Features/           # SpecFlow feature files containing test scenarios
├── GmailToken/         # Gmail token used for authentication
├── Hooks/              # Hooks for setup and teardown (Before/After scenario)
├── PageObjects/        # Page Object Models representing UI elements and actions       
├── TestData/           # External data files used for test inputs and validations
├── TestSupport/        # Core utilities, base classes, and reusable components
├── pw.settings.json    # Playwright settings configuration
├── test.settings.json  # Environment-specific test configuration
```

---

## ✅ Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- A supported IDE (Visual Studio or Rider)
- Appropriate WebDriver (e.g., ChromeDriver, GeckoDriver)

---

## 📌 Notes

- Ensure that the WebDriver version matches your browser version.
- You can extend the framework by creating new Page Object classes and test scenarios as needed.

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).

## 📝 Sample Test Case (Gherkin Format)

```gherkin
Feature: Seznam Email - Send Email

  Scenario: Sending an email with an attachment
    Given the user is logged into the application
    When the user sends an email with an attachment
    Then the email should be sent successfully
    And the recipient should receive the email
```
