# Testing conventions

Rules for tests in this repo. Read the matching section before writing Postman scripts or date-relative tests.

## Dates

- Default test-helper dates are `new DateTime(2026, 01, 01)` (fixed literal) project-wide.
- Exception: future-date guard tests use `DateTime.Now.AddYears(N)` with a small N (e.g. `AddYears(10)`), because the guard is relative to now.
- Exception, scoped to `CashBalanceHistoryApiTests.cs` (or any future test file proving a `days`-relative-to-today window): helper defaults use a `DateTime.Today`-based value, because a fixed past literal cannot exercise a relative-to-today window.
- In such a file, any test that creates several related or dated entities reads `DateTime.Today` exactly ONCE, into a single value shared by every helper call. Two helpers that each default to `DateTime.Today` could land on different calendar dates if the test runs across midnight.
- Standing pattern: a `private readonly DateTime _today = DateTime.Today;` instance field on the test class. NUnit's default lifecycle (`SingleInstance`) constructs the class once and reuses it for every `[Test]` in the fixture, so the field is read once per fixture run. Pass `_today` explicitly (or rely on `date ?? _today` defaults); for mixed recency use `_today.AddDays(-N)`.
- When a date is passed explicitly, use a named argument (e.g. `saleDate: new DateTime(2026, 01, 01)`).

## Assertions (NUnit)

- Existence/precondition checks on a looked-up row (e.g. a `Find` result `Is.Not.Null`) are plain single asserts placed BEFORE the property asserts, never inside `Assert.Multiple`.
- Two or more independent property asserts go in ONE flat `Assert.Multiple` per test; a single assert stays plain.
- Expected values for seeded data are literals the test chose (e.g. `199.98m`, `-49.99m`, `_today`, `PaymentMethod.Cash`), never values read back from the API's create responses. Find rows by id or `SourceType` + `SourceId`, never by index. Decimal literals carry the `m` suffix.
- Any test proving sign or branch logic gets a mutation check before commit: break the logic, confirm the test fails on exactly the expected asserts, revert, re-run build and tests, confirm `git diff` shows only the test file.
- Failure messages stay on status-code asserts only.

## Postman scripts

- (a) One question per `pm.test`. Each request asserts only what it owns: a setup request gets a status check plus a check that the data later steps need exists. Do not assert generated values (expense id, delivery item ids, createdAt) or things covered elsewhere.
- (b) A chained flow saves a variable only on the success status (`if (pm.response.code === 201) { ... }`). Setup requests of new chained flows start with a pre-request `pm.collectionVariables.unset(...)` of the variables they set, so a failed run cannot leave a stale value. Retrofitting older requests is optional.
- (c) Expected values are literals I chose, never copied from the response or computed from the same inputs. Keep inputs and expected value visibly connected with a short arithmetic comment and use clean numbers. Captured SKU/id values are test input, not expectations.
- (d) Find items in a response array by id, never by index, with the existence check as its own assert first.
- (e) Cash is asserted only as a delta, never as an absolute value; stock on a freshly created flow product may be asserted absolutely.
- (f) Every check is mutation-checked before commit: break the logic on purpose, confirm the expected failure, revert, re-run.
- (g) Script order: the status test comes FIRST, then the response parse, then the dependent tests, so a response with no JSON body still reports the status failure.
- (h) Parse the response once (`const body = pm.response.json()`) and reuse `body`.
- (i) Dependent assertions use optional chaining (`saleItem?.quantity`) so a missing item fails with a clean assertion message, not a TypeError.
- (j) Never wrap a test in an `if`: a skipped test looks like a pass. A deliberate skip uses `pm.test.skip`. If a variable needs a guard, make the guard its own test (`Number.isFinite`).
- (k) JSON request bodies use numbers, not quoted strings (ASP.NET silently coerces quoted numbers and hides a type error).
- (l) Postman stores collection variables as strings: convert with `Number(...)` before comparing or subtracting.
- (m) Ownership: assert a computed value at the request that changes its inputs (`totalAmount` at add-item, not at close; close owns only `isClosed`).
- (n) Known limitation: never re-run the sale-items request alone (it adds a second item and doubles the total); always run the folder from its first request.
- (o) Decimal `eql` in JS is exact on binary floating point: parsed response values compared to literals are safe, whole-number literals are safest, never compute the expected value in the test.
- Own-guard messages from entity constructors are checked with `.to.include` on the stable text copied from the guard, not `.eql`, because .NET appends `(Parameter 'x')`. Framework validation (ValidationProblemDetails) is status-only.
- Collections run against the local API only (`http://localhost:5208`), never a deployed server. After every re-export, hand-edit the exported JSON so `baseUrl` is `http://localhost:5208` and check the other variables are empty.
- (p) Requests that can fail with an empty body (any protected request: 401/403) parse inside each dependent test, not before it, so a missing body fails that test cleanly instead of crashing the script. Retrofitting older requests is optional.
