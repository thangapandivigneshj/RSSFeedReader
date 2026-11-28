# Quickstart: RSS Feed Subscription Management

This guide validates the implemented local subscription-management MVP.

## Prerequisites

- Install the .NET 10 SDK selected by `plan.md` (`dotnet --list-sdks` should include a
  `10.0.x` SDK).
- On this Windows host, the system `dotnet` command may resolve SDK 9 before the
  per-user SDK 10 install; if so, invoke it with
  `& "$env:USERPROFILE\.dotnet\dotnet.exe"` followed by the desired command.
- Run commands from the repository root.
- Use two terminals so the API and UI can run at the same time.

## Start the application

1. Start the API:

   ```powershell
   dotnet run --project backend/RSSFeedReader.Api
   ```

   The API is expected at `http://localhost:5151`.

2. Confirm that the frontend configuration points to `http://localhost:5151/api/` and
   that the API allows the local frontend origin.

3. Start the UI in the second terminal:

   ```powershell
   dotnet run --project frontend/RSSFeedReader.UI
   ```

   Open the frontend at `http://localhost:5213`.

## Validate the subscription flow

1. Confirm the list starts empty.
2. Submit `https://example.invalid/feed.xml`. Confirm it appears without a feed request.
3. Submit the same value again. Confirm both entries remain visible in insertion order.
4. Submit whitespace-only input. Confirm that no entry is added.
5. Submit a second distinct URL. Confirm it appears after the existing entries without a
   page reload.
6. Restart the application. Confirm the list is empty for the new session.

## Validate the API contract

With the API running, query the list:

```powershell
Invoke-RestMethod -Uri 'http://localhost:5151/api/subscriptions' -Method Get
```

Add a URL value:

```powershell
Invoke-RestMethod `
  -Uri 'http://localhost:5151/api/subscriptions' `
  -Method Post `
  -ContentType 'application/json' `
  -Body '{"url":"https://example.invalid/feed.xml"}'
```

Expected behavior is defined in [contracts/openapi.yaml](contracts/openapi.yaml). An
empty or whitespace-only URL value returns HTTP 400; feed retrieval is not part of this
MVP.

## Run automated tests

From the repository root, run the focused API tests. The browser test requires the API
and UI to be running in separate terminals as described above.

```powershell
dotnet test tests/RSSFeedReader.Api.Tests
dotnet test tests/RSSFeedReader.E2E.Tests
```

On the first browser-test run, build its project and install the Playwright Chromium
browser:

```powershell
dotnet build tests/RSSFeedReader.E2E.Tests
.\tests\RSSFeedReader.E2E.Tests\bin\Debug\net10.0\playwright.ps1 install chromium
```

The end-to-end test verifies the primary add-and-display scenario against the running
application and confirms the browser does not request the submitted feed URL.
