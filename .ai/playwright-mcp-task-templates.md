# Playwright MCP Task Templates

Use these prompts when reviewing the SauceDemo C# Playwright .NET Page Objects with Playwright MCP.

Always follow the project rules from:

```text
.ai/playwright-mcp-instructions.md
```

Do not modify files unless the prompt explicitly allows implementation.

### 1. LoginPage Review
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP in isolated mode to navigate to https://www.saucedemo.com/.
Inspect the login page using accessibility snapshots.

Compare the discovered page objects with:
SauceDemo.Tests/Pages/LoginPage.cs

Do not modify files.

Return:
1. visible login page elements,
2. recommended Playwright .NET locators,
3. current locator quality in LoginPage.cs,
4. missing page readiness assertions,
5. missing negative login assertions, if any,
6. stability risks,
7. recommended changes grouped by file.

Expected ownership:
- username field -> LoginPage.cs
- password field -> LoginPage.cs
- login button -> LoginPage.cs
- login error message -> LoginPage.cs
- login page readiness assertion -> LoginPage.cs

### 2. InventoryPage Review
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP in isolated mode.

Steps:
1. Navigate to https://www.saucedemo.com/.
2. Log in as standard_user with password secret_sauce.
3. Inspect the inventory page using accessibility snapshots.

Compare the discovered page objects with:
SauceDemo.Tests/Pages/InventoryPage.cs

Do not modify files.

Return:
1. visible inventory page elements,
2. recommended Playwright .NET locators,
3. current locator quality in InventoryPage.cs,
4. missing page readiness assertions,
5. missing product/cart assertions,
6. stability risks,
7. recommended changes grouped by file.

Expected ownership:
- inventory page title -> InventoryPage.cs
- product list -> InventoryPage.cs
- specific product card -> InventoryPage.cs
- add to cart button -> InventoryPage.cs
- cart badge -> InventoryPage.cs
- cart link -> InventoryPage.cs

### 3. CartPage Review
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP in isolated mode.

Steps:
1. Navigate to https://www.saucedemo.com/.
2. Log in as standard_user with password secret_sauce.
3. Add "Sauce Labs Bolt T-Shirt" to the cart.
4. Open the cart.
5. Inspect the cart page using accessibility snapshots.

Compare the discovered page objects with:
SauceDemo.Tests/Pages/CartPage.cs

Do not modify files.

Return:
1. visible cart page elements,
2. recommended Playwright .NET locators,
3. current locator quality in CartPage.cs,
4. missing cart page readiness assertions,
5. missing cart item assertions,
6. stability risks,
7. recommended changes grouped by file.

Expected ownership:
- cart page title -> CartPage.cs
- cart item name -> CartPage.cs
- cart item quantity -> CartPage.cs
- checkout button -> CartPage.cs
- continue shopping button -> CartPage.cs
- remove button -> CartPage.cs, if tested

### 4. CheckoutPage - Information Step Review
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP in isolated mode.

Steps:
1. Navigate to https://www.saucedemo.com/.
2. Log in as standard_user with password secret_sauce.
3. Add "Sauce Labs Bolt T-Shirt" to the cart.
4. Open the cart.
5. Click Checkout.
6. Inspect the checkout information page using accessibility snapshots.

Compare the discovered page objects with:
SauceDemo.Tests/Pages/CheckoutPage.cs

Do not modify files.

Return:
1. visible checkout information page elements,
2. recommended Playwright .NET locators,
3. current locator quality in CheckoutPage.cs,
4. missing form readiness assertions,
5. missing validation/error assertions, if any,
6. stability risks,
7. recommended changes grouped by file.

Expected ownership:
- first name field -> CheckoutPage.cs
- last name field -> CheckoutPage.cs
- postal code field -> CheckoutPage.cs
- continue button -> CheckoutPage.cs
- cancel button -> CheckoutPage.cs
- checkout validation error -> CheckoutPage.cs

### 5. CheckoutPage - Overview Step Review
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP in isolated mode.

Steps:
1. Navigate to https://www.saucedemo.com/.
2. Log in as standard_user with password secret_sauce.
3. Add "Sauce Labs Bolt T-Shirt" to the cart.
4. Open the cart.
5. Click Checkout.
6. Fill checkout information:
    - First name: Test
    - Last name: User
    - Postal code: LV-1001
7. Continue to checkout overview.
8. Inspect the checkout overview page using accessibility snapshots.

Compare the discovered page objects with:
SauceDemo.Tests/Pages/CheckoutPage.cs

Do not modify files.

Return:
1. visible checkout overview elements,
2. recommended Playwright .NET locators,
3. current locator quality in CheckoutPage.cs,
4. missing overview readiness assertions,
5. missing product, payment, shipping, price, tax, and total assertions,
6. stability risks,
7. recommended changes grouped by file.

Expected ownership:
- checkout overview title -> CheckoutPage.cs
- product name -> CheckoutPage.cs
- item total -> CheckoutPage.cs
- tax -> CheckoutPage.cs
- total -> CheckoutPage.cs
- finish button -> CheckoutPage.cs
- cancel button -> CheckoutPage.cs

# 6. CheckoutPage - Complete Step Review
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP in isolated mode.

Steps:
1. Navigate to https://www.saucedemo.com/.
2. Log in as standard_user with password secret_sauce.
3. Add "Sauce Labs Bolt T-Shirt" to the cart.
4. Open the cart.
5. Click Checkout.
6. Fill checkout information:
    - First name: Test
    - Last name: User
    - Postal code: LV-1001
7. Continue to checkout overview.
8. Click Finish.
9. Inspect the checkout complete page using accessibility snapshots.

Compare the discovered page objects with:
SauceDemo.Tests/Pages/CheckoutPage.cs

Do not modify files.

Return:
1. visible checkout complete page elements,
2. recommended Playwright .NET locators,
3. current locator quality in CheckoutPage.cs,
4. missing order completion assertions,
5. missing URL or page state assertions,
6. stability risks,
7. recommended changes grouped by file.

Expected ownership:
- complete page title -> CheckoutPage.cs
- success message -> CheckoutPage.cs
- completion description -> CheckoutPage.cs
- back home button -> CheckoutPage.cs, if tested

# 7. Full Purchase Flow Review
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP in isolated mode to execute the full purchase flow:

1. Navigate to https://www.saucedemo.com/.
2. Log in as standard_user with password secret_sauce.
3. Add "Sauce Labs Bolt T-Shirt" to the cart.
4. Open the cart.
5. Proceed to checkout.
6. Fill checkout information:
    - First name: Test
    - Last name: User
    - Postal code: LV-1001
7. Continue to checkout overview.
8. Verify that the correct product is shown.
9. Finish checkout.
10. Verify the order confirmation page.

Compare the observed flow with:
- SauceDemo.Tests/Tests/PurchaseTests.cs
- SauceDemo.Tests/Pages/LoginPage.cs
- SauceDemo.Tests/Pages/InventoryPage.cs
- SauceDemo.Tests/Pages/CartPage.cs
- SauceDemo.Tests/Pages/CheckoutPage.cs

Do not modify files.

Return:
1. observed flow steps,
2. current test coverage quality,
3. missing assertions,
4. locator stability risks,
5. Page Object ownership issues,
6. suggested improvements grouped by file,
7. risk level of each suggested improvement.

Expected ownership:
- test flow orchestration -> PurchaseTests.cs
- low-level UI actions -> Page Objects
- page-specific assertions -> Page Objects
- business-readable Allure steps -> PurchaseTests.cs

# 8. Safe Implementation Prompt
Use this only after reviewing proposed changes.
Use the project rules from .ai/playwright-mcp-instructions.md.

Implement only the approved changes from the previous review.

Scope:
<describe exact approved changes here>

Rules:
- use C# Playwright .NET syntax,
- keep NUnit,
- keep Page Object Model,
- keep Allure,
- avoid hard waits,
- avoid broad retries,
- do not change unrelated files,
- do not convert anything to TypeScript,
- do not change CI unless explicitly requested.

After implementation, return:
1. files changed,
2. exact changes made,
3. why each change improves stability or maintainability,
4. how to verify locally,
5. any remaining risks.

### 9. Defect Investigation Prompt
Use this when a UI test fails.
Use the project rules from .ai/playwright-mcp-instructions.md.

Investigate the failing C# Playwright test:

<insert failing test name>
<insert failure message>
<insert relevant stack trace if available>

Use Playwright MCP to reproduce the affected flow in isolated mode.
Do not modify files.

Return:
1. probable root cause,
2. whether this is an application issue or test issue,
3. reproducible steps,
4. affected Page Object or test file,
5. recommended fix,
6. risk of the fix,
7. whether more assertions or better evidence are needed.

### 10. Locator Review Prompt
Use this when reviewing locator quality only.
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP to inspect the relevant page with accessibility snapshots.
Review only locator quality.

Target file:
<insert Page Object file path>

Do not modify files.

Return:
1. each existing locator,
2. whether it is stable or brittle,
3. recommended replacement if needed,
4. reason for the recommendation,
5. whether the replacement is based on role, label, placeholder, text, or data-test,
6. risk level of changing it.

### 11. Assertion Review Prompt
Use this when reviewing assertion quality only.
Use the project rules from .ai/playwright-mcp-instructions.md.

Use Playwright MCP to inspect the relevant page state.
Review only assertion quality.

Target file:
<insert Page Object or test file path>

Do not modify files.

Return:
1. existing assertions,
2. missing readiness assertions,
3. missing business assertions,
4. assertions that are too weak or too implementation-specific,
5. recommended Playwright .NET assertions,
6. risk level of each recommendation.

### 12. AI Output Requirements
For every review, return recommendations in this format:
File: <path>

Finding:
<what was found>

Risk:
<low, medium, high>

Recommendation:
<what should change>

Reason:
<why this improves stability, maintainability, or execution speed>

Suggested code:
<code snippet if useful>
Implementation must not start until explicitly requested.