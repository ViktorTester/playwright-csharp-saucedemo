# SauceDemo Playwright C# Automation

Automated UI test project for the Sauce Labs Sample Application:

https://www.saucedemo.com/

The project is implemented with C#, Playwright for .NET, NUnit, Page Object Model, GitHub Actions, and Allure reporting.

---

## Test Objective

The goal of this automated test is to verify that a standard user can successfully purchase a T-shirt from the SauceDemo application.

This is an end-to-end smoke/regression test covering the critical purchase flow:

- login
- product selection
- cart validation
- checkout information
- order overview validation
- purchase confirmation

Risk level: high, because checkout is a business-critical user journey.

---

## Automated Test Scenario

### Test Case: Standard user can purchase a T-shirt

| Step | Action | Expected Result |
|---|---|---|
| 1 | Open SauceDemo login page | Login page is displayed and ready for authentication |
| 2 | Login with valid standard user credentials | User is redirected to the inventory page |
| 3 | Add Sauce Labs Bolt T-Shirt to the cart | Cart badge shows 1 item |
| 4 | Open the cart | Selected T-shirt is visible in the cart |
| 5 | Proceed to checkout | Checkout information page is displayed |
| 6 | Fill checkout information | User can continue to checkout overview |
| 7 | Verify product on checkout overview page | Correct T-shirt is displayed in the order summary |
| 8 | Finish checkout | Order confirmation page is displayed |
| 9 | Verify success message | Purchase is completed successfully |

Expected final result:

```text
Thank you for your order!
```

---

## Tech Stack

- C#
- .NET
- Playwright for .NET
- NUnit
- Page Object Model
- GitHub Actions
- Allure Report

---

## Project Structure

```text
SauceDemo.Tests/
  Base/
    BaseUiTest.cs
  Config/
    Credentials.cs
    TestSettings.cs
  Pages/
    CartPage.cs
    CheckoutPage.cs
    InventoryPage.cs
    LoginPage.cs
  TestData/
    CheckoutTestData.cs
  Tests/
    PurchaseTests.cs
  allureConfig.json
  SauceDemo.Tests.csproj

.github/
  workflows/
    playwright.yml

SauceDemo.slnx
README.md
```

---

## Prerequisites

Install the following tools:

- JetBrains Rider
- .NET SDK
- Git
- PowerShell
- Allure Commandline, optional for local report generation

Check .NET installation:

```bash
dotnet --version
```

Check Git installation:

```bash
git --version
```

Check PowerShell installation:

```bash
pwsh --version
```

If PowerShell is not installed on macOS, install it with Homebrew:

```bash
brew install --cask powershell
```

---

## Local Setup

Clone the repository:

```bash
git clone <repository-url>
cd <repository-folder>
```

Restore dependencies:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

Install Playwright browsers:

```bash
pwsh SauceDemo.Tests/bin/Debug/net10.0/playwright.ps1 install
```

If you run tests in Release configuration, install browsers from the Release output path after build:

```bash
pwsh SauceDemo.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
```

---

## Environment Variables

Credentials must not be hardcoded in the test code.

Set them as environment variables before running tests locally:

```bash
export SAUCE_USERNAME=standard_user
export SAUCE_PASSWORD=secret_sauce
```

Alternatively, run the test in one command:

```bash
SAUCE_USERNAME=standard_user SAUCE_PASSWORD=secret_sauce dotnet test
```

---

## Run Tests Locally

From the repository root:

```bash
SAUCE_USERNAME=standard_user SAUCE_PASSWORD=secret_sauce dotnet test
```

Or run the test project directly:

```bash
SAUCE_USERNAME=standard_user SAUCE_PASSWORD=secret_sauce dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj
```

To run with Release configuration:

```bash
SAUCE_USERNAME=standard_user SAUCE_PASSWORD=secret_sauce dotnet test SauceDemo.Tests/SauceDemo.Tests.csproj --configuration Release
```

---

## Test Evidence and Reports

The framework collects test evidence for better defect reproducibility:

- Playwright trace for every test
- screenshot on failure
- Allure attachments
- NUnit test results in CI

Playwright traces and screenshots are stored under:

```text
SauceDemo.Tests/TestResults
```

A trace can be opened with:

```bash
pwsh SauceDemo.Tests/bin/Debug/net10.0/playwright.ps1 show-trace <path-to-trace.zip>
```

---

## Allure Report

The project generates Allure results after test execution.

Generate the Allure report locally:

```bash
allure generate SauceDemo.Tests/allure-results --clean -o SauceDemo.Tests/allure-report
```

Open the report:

```bash
allure open SauceDemo.Tests/allure-report
```

If Allure is not installed locally, install it first:

```bash
npm install -g allure-commandline
```

---

## CI/CD Pipeline

The project includes a GitHub Actions pipeline:

```text
.github/workflows/playwright.yml
```

The pipeline runs automatically on:

- push to `main` or `master`
- pull request to `main` or `master`
- manual run through `workflow_dispatch`

Pipeline steps:

1. Checkout repository
2. Setup .NET
3. Restore dependencies
4. Build project
5. Install Playwright browsers
6. Run NUnit Playwright tests
7. Generate Allure report
8. Upload test artifacts

---

## GitHub Secrets

The pipeline requires the following repository secrets:

| Secret Name | Value |
|---|---|
| `SAUCE_USERNAME` | `standard_user` |
| `SAUCE_PASSWORD` | `secret_sauce` |

Add them in GitHub:

```text
Repository -> Settings -> Secrets and variables -> Actions -> New repository secret
```

The workflow injects them into the test run as environment variables:

```yml
env:
  SAUCE_USERNAME: ${{ secrets.SAUCE_USERNAME }}
  SAUCE_PASSWORD: ${{ secrets.SAUCE_PASSWORD }}
```

---

## CI Artifacts

After each pipeline run, the following artifacts are uploaded:

- Allure report
- Allure results
- Playwright traces and screenshots
- NUnit test results

These artifacts can be downloaded from the GitHub Actions run page.

---

## Quality Notes

This project follows practical UI automation principles:

- Page Object Model for maintainability
- environment variables for credentials
- no hardcoded secrets
- stable Playwright locators
- explicit test steps and expected outcomes
- reproducible defect evidence through traces, screenshots, and reports
- CI/CD execution through GitHub Actions

