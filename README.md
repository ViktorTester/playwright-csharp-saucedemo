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
- Playwright MCP for AI-assisted browser inspection

---

## Project Structure

```text
.ai/
  playwright-mcp-instructions.md
  playwright-mcp-task-templates.md

.vscode/
  mcp.json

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

Note:

- `.ai/playwright-mcp-instructions.md` contains project-specific rules for AI-assisted work.
- `.vscode/mcp.json` contains the Playwright MCP server configuration for VS Code.
- If Cursor is used, `.cursor/mcp.json` can be added separately.

---

## Prerequisites

Install the following tools:

- JetBrains Rider
- .NET SDK
- Git
- PowerShell
- Node.js 18 or higher, required for Playwright MCP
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

Check Node.js installation:

```bash
node --version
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

## Playwright MCP Workflow

Playwright MCP is used in this project as an AI-assisted browser exploration tool.

It helps inspect the application through accessibility snapshots, validate locators, compare the current UI with existing Page Objects, and propose improvements for Playwright .NET tests.

Playwright MCP does not replace the existing C# test framework. The source of truth remains the C# Playwright .NET code.

### Usage Rules

Before suggesting test changes, the AI assistant should:

1. Use Playwright MCP to navigate to the target page.
2. Inspect the page using accessibility snapshots.
3. Identify visible user-facing elements.
4. Recommend Playwright .NET locators.
5. Map each action or assertion to the correct Page Object.
6. Explain locator stability risks.
7. Propose changes grouped by file.

The assistant must not modify files unless explicitly asked.

### Project AI Instructions

Project-specific AI rules are stored in:

```text
.ai/playwright-mcp-instructions.md
```

Use these rules whenever asking the AI assistant to inspect pages or suggest code changes.

### MCP Browser State

Use isolated MCP sessions by default.

The recommended MCP mode for this project is:

```text
--isolated
This keeps browser inspection reproducible because cookies, localStorage, and previous login state are not reused between MCP sessions.

Persistent browser profiles should not be used for login or checkout flow analysis unless explicitly needed.

For this project, the expected MCP workflow is:
clean browser state -> inspect page -> recommend C# locators -> map actions to Page Objects -> propose changes
```

### MCP Tooling Scripts

This repository includes `package.json` only for local MCP/tooling commands.

It does not replace the C# Playwright .NET test framework.

Available scripts:

```bash
npm run mcp
npm run mcp:headed
npm run mcp:help
npm run test:dotnet
npm run test:dotnet:project
```

Use npm run mcp:help to verify that Playwright MCP can be started locally.
Use dotnet test as the primary test execution command.

### First MCP Prompt

Use this prompt to verify that MCP is connected correctly:

```text
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP to navigate to https://www.saucedemo.com/.
Inspect the login page using accessibility snapshots.
Do not modify files yet.

Return:
1. visible page objects,
2. recommended Playwright .NET locators,
3. risks for test stability,
4. which existing Page Object should own each action,
5. whether LoginPage.cs needs changes.
```

### Existing Page Object Review Prompt

Use this prompt when comparing the live page with existing Page Objects:

```text
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP to inspect https://www.saucedemo.com/ with accessibility snapshots.
Compare the discovered page objects with the existing C# Page Object files.

Do not modify files.

Return:
1. locators that are already good,
2. locators that should be improved,
3. missing assertions,
4. missing Page Object methods,
5. recommended changes grouped by file.
```

### Safe Implementation Prompt

Use this prompt only when file changes are allowed:

```text
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP to inspect the relevant page first.
Then update only the required C# files.

Rules:
- use Playwright .NET syntax,
- keep Page Object Model,
- avoid hard waits,
- prefer role/label/placeholder/data-test locators,
- keep tests business-readable,
- do not change unrelated files.

After changes, summarize:
1. files changed,
2. why each change was made,
3. how to run the affected tests.
```

### Recommended Workflow

1. Ask the AI assistant to inspect the page with MCP.
2. Ask for observed UI elements and recommended C# locators.
3. Ask the assistant to compare findings with existing Page Objects.
4. Review proposed changes before implementation.
5. Apply one logical change at a time.
6. Run affected tests locally.
7. Commit only reviewed code and useful documentation.

### What MCP Should Improve

MCP should help with:

- validating locators against the real UI
- discovering better accessible locators
- identifying missing page readiness assertions
- checking whether Page Objects own the correct actions
- improving test stability before implementation
- reducing guesswork when updating tests

MCP should not be used to:

- blindly generate tests
- bypass Page Object Model
- introduce hard waits
- add broad retries to hide flaky tests
- rewrite the framework without a clear reason
- convert the project from C# to TypeScript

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
## MCP Task Templates

Reusable task prompts are stored in:
```text
.ai/playwright-mcp-task-templates.md
```

Use them for structured review of:
```text
- LoginPage.cs
- InventoryPage.cs
- CartPage.cs
- CheckoutPage.cs
- full purchase flow
- failing tests
- locator quality
- assertion quality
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
- Playwright MCP usage for controlled UI inspection before code changes

---

## Repository Hygiene

Generated artifacts and local IDE files should not be committed.

Keep the repository focused on source code, configuration, documentation, and CI files.

Do not commit:

- `bin/`
- `obj/`
- `TestResults/`
- `allure-results/`
- `allure-report/`
- `.idea/`
- `.DS_Store`
- `._*`

If these files appear locally, remove them and make sure `.gitignore` covers them.
