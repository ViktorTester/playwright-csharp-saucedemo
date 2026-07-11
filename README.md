# Playwright MCP Instructions for SauceDemo C# Test Project

## Project Context

This repository is a UI automation project for SauceDemo.

Project stack:

- Language: C#
- Test framework: NUnit
- Browser automation: Playwright for .NET
- Architecture: Page Object Model
- Reporting: Allure
- Target application: https://www.saucedemo.com/
- Main scenario: standard user can purchase "Sauce Labs Bolt T-Shirt"

The goal is to keep tests stable, readable, maintainable, and suitable for CI execution.

Use these instructions whenever Playwright MCP is used to inspect the application or suggest changes to the test framework.

---

## Playwright MCP Workflow

Playwright MCP is used in this project as an AI-assisted browser exploration tool.

It helps inspect the application through accessibility snapshots, validate locators, compare the current UI with existing Page Objects, and propose improvements for Playwright .NET tests.

Playwright MCP does not replace the existing C# test framework.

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

## Core Rule

Use Playwright MCP for browser exploration and page inspection.

Do not modify project files unless explicitly asked.

Before proposing code changes:

1. Navigate to the target page using Playwright MCP.
2. Inspect the page using accessibility snapshots.
3. Identify visible user-facing elements.
4. Recommend Playwright .NET locators.
5. Map each action or assertion to the correct existing Page Object.
6. Explain the stability risk of each locator or flow assumption.
7. Propose changes grouped by file.

---

## Code Generation Rules

Always generate C# Playwright .NET code.

Correct examples:

```csharp
_page.GetByPlaceholder("Username");
_page.GetByPlaceholder("Password");
_page.GetByRole(AriaRole.Button, new() { Name = "Login" });
await Assertions.Expect(locator).ToBeVisibleAsync();
```

Do not generate TypeScript unless explicitly requested.

Incorrect examples:

```ts
await page.locator("#login-button").click();
await page.waitForTimeout(1000);
```

---

## Locator Strategy

Prefer locators in this order:

1. `GetByRole(...)`
2. `GetByLabel(...)`
3. `GetByPlaceholder(...)`
4. `GetByText(...)`
5. Stable `data-test` or `data-testid` attributes
6. CSS selectors only as a last resort

Avoid brittle selectors:

- deep CSS chains
- `nth-child`
- layout-based selectors
- XPath unless there is no better option
- text selectors for dynamic or localized text unless the text is a business assertion

When using MCP, base locator recommendations on the actual accessibility snapshot whenever possible.

---

## Wait Strategy

Use Playwright auto-waiting and web-first assertions.

Preferred:

```csharp
await Assertions.Expect(locator).ToBeVisibleAsync();
await Assertions.Expect(_page).ToHaveURLAsync("https://www.saucedemo.com/inventory.html");
```

Avoid:

```csharp
await _page.WaitForTimeoutAsync(1000);
await Task.Delay(1000);
```

Hard waits are allowed only when explicitly justified and documented, which should be rare.

Do not add broad retries to hide flaky behavior. Fix the root cause instead.

---

## Page Object Ownership

Keep UI actions and page-specific assertions inside Page Objects.

Current Page Objects:

### `LoginPage.cs`

Owns:

- opening the login page
- username field
- password field
- login button
- login action
- login page readiness assertions
- login error assertions

### `InventoryPage.cs`

Owns:

- inventory page readiness
- product list assertions
- product selection
- cart badge assertion
- opening the cart

### `CartPage.cs`

Owns:

- cart page readiness
- cart item assertions
- checkout navigation

### `CheckoutPage.cs`

Owns:

- checkout information form
- checkout overview assertions
- finish order action
- order completion assertion

Tests should describe the business flow only.

Do not put low-level locators directly into test classes unless the test is intentionally proving locator-specific behavior.

---

## Test Design Principles

Follow risk-based testing.

For this project, the checkout flow is high-risk because it represents a critical purchase journey.

Each test should have:

- clear business objective
- reproducible setup
- stable assertions
- minimal dependency on execution order
- no hidden dependency on previous tests
- readable Allure steps
- meaningful failure evidence

Recommended smoke test objective:

```text
A standard user can log in, add a product to the cart, complete checkout, and see the successful order confirmation.
```

Recommended regression areas:

- locked out user cannot log in
- invalid credentials show an error
- cart badge updates after adding or removing products
- checkout requires first name, last name, and postal code
- checkout overview shows correct product and total
- completed order page shows confirmation

---

## Allure Rules

Keep Allure steps business-readable.

Good example:

```csharp
await AllureApi.Step("Log in as standard user", async () =>
{
    await loginPage.Login(Credentials.Username, Credentials.Password);
    await inventoryPage.AssertPageLoaded();
});
```

Avoid low-value step names:

```csharp
await AllureApi.Step("Click button", async () =>
{
    ...
});
```

Step names should describe user intent or business behavior, not only technical actions.

---

## Change Scope Rules

When asked to implement changes:

1. Propose the change list first.
2. Change one logical area at a time.
3. Mention exact files.
4. Provide complete code blocks for changed files or precise snippets for small changes.
5. Explain why the change improves stability, maintainability, or execution speed.
6. Do not introduce unrelated refactoring.
7. Do not change project architecture unless explicitly requested.

---

## Required Output Format for Implementation Guidance

Use this format:

```text
File: <path>

Change:
<what to add, remove, or replace>

Reason:
<why this improves stability, maintainability, readability, or speed>

Code:
<complete code block or precise snippet>

How to verify:
<command to run>
```

---

## MCP Prompt Template - Page Analysis

Use this prompt when analyzing a page:

```text
Use Playwright MCP to navigate to <URL>.
Inspect the page using accessibility snapshots.
Do not modify files yet.

Return:
1. visible page objects,
2. recommended Playwright .NET locators,
3. stability risks,
4. the existing Page Object that should own each action or assertion,
5. suggested code changes, but only as a proposal.
```

---

## MCP Prompt Template - Existing POM Review

Use this prompt when comparing the browser page with existing Page Objects:

```text
Use Playwright MCP to inspect <URL> with accessibility snapshots.
Compare the discovered page objects with the existing C# Page Object files.

Do not modify files.

Return:
1. locators that are already good,
2. locators that should be improved,
3. missing assertions,
4. missing Page Object methods,
5. recommended changes grouped by file.
```

---

## MCP Prompt Template - Safe Implementation

Use this prompt when implementation is allowed:

```text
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

---

## Forbidden Changes Unless Explicitly Requested

Do not:

- convert the project to TypeScript
- replace NUnit
- replace Playwright .NET
- remove Allure
- remove Page Object Model
- add Selenium
- add Cypress
- add sleeps or hard waits
- add broad retries to hide flaky tests
- store credentials in source code
- make CI dependent on local machine paths
- commit generated artifacts such as `bin/`, `obj/`, `allure-results/`, or `allure-report/`

---

## Practical AI Behavior

When working on this project:

- be precise
- prefer small, reviewable changes
- explain root cause before solution
- keep C# examples production-ready
- mention risk level when proposing test changes
- prefer maintainability over cleverness
- optimize for stable CI execution
- avoid speculative changes not supported by MCP inspection or existing code
