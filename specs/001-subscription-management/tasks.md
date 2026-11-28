---
description: "Implementation tasks for RSS Feed Reader subscription management"
---

# Tasks: RSS Feed Subscription Management

**Input**: Design documents in `specs/001-subscription-management/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/openapi.yaml`, and `quickstart.md`

**Tests**: Focused API and browser integration tests are included because the project constitution requires tests for changed behavior and API/UI integration.

**Organization**: Tasks are grouped by user story. This feature has one P1 story.

## Phase 1: Setup

**Purpose**: Establish the .NET solution and independent application/test projects.

- [X] T001 Pin the repository to SDK 10.0.100 with `latestFeature` roll-forward in `global.json`, install a matching .NET 10 SDK, and confirm `dotnet --list-sdks` lists a 10.0.x SDK.
- [X] T002 [P] Add root .NET build-output ignores to `.gitignore`.
- [X] T003 Create the root solution in `RSSFeedReader.sln`.
- [X] T004 [P] Create the ASP.NET Core Web API project targeting .NET 10 in `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`.
- [X] T005 [P] Create the Blazor WebAssembly project targeting .NET 10 in `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`.
- [X] T006 [P] Create the xUnit API test project with ASP.NET Core integration-test dependencies in `tests/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`.
- [X] T007 [P] Create the xUnit and Playwright for .NET browser test project in `tests/RSSFeedReader.E2E.Tests/RSSFeedReader.E2E.Tests.csproj`.
- [X] T008 Add the API, frontend, and test projects to `RSSFeedReader.sln`.

**Checkpoint**: The solution restores and builds its empty starter projects with the .NET 10 SDK.

---

## Phase 2: Foundational

**Purpose**: Prepare shared configuration and remove template routing conflicts before feature work.

- [X] T009 [P] Configure the API launch profile for `http://localhost:5151`, allow only frontend origins `http://localhost:5213` and `https://localhost:7025`, and expose the API entry point to the test host in `backend/RSSFeedReader.Api/Properties/launchSettings.json` and `backend/RSSFeedReader.Api/Program.cs`.
- [X] T010 [P] Configure frontend launch profiles for `http://localhost:5213` and `https://localhost:7025`, set the API base URL to `http://localhost:5151/api/`, and register the API `HttpClient` in `frontend/RSSFeedReader.UI/Properties/launchSettings.json`, `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`, and `frontend/RSSFeedReader.UI/Program.cs`.
- [X] T011 [P] Remove the template `Home.razor`, `Counter.razor`, and `Weather.razor` pages and their links from `frontend/RSSFeedReader.UI/Pages/` and `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`, leaving the root route available for the subscriptions page.

**Checkpoint**: Backend/frontend ports and CORS agree with the stakeholder configuration; no template page conflicts with the feature route.

---

## Phase 3: User Story 1 - Add and View Subscriptions (Priority: P1) MVP

**Goal**: Let the local user submit URL text and immediately see every accepted subscription in insertion order for the current application session.

**Independent Test**: Start with an empty list; add non-empty URL text, including an unreachable URL and a repeated value; verify all submissions appear in order without a feed request. Verify whitespace-only input adds nothing and a new application session starts with an empty list.

### Tests for User Story 1

Tests precede implementation and are expected to fail until the story is implemented.

- [X] T012 [P] [US1] Add API integration tests for empty-list GET, successful POST, insertion order, repeated values, whitespace-only rejection, and no feed retrieval in `tests/RSSFeedReader.Api.Tests/SubscriptionsEndpointTests.cs`.
- [X] T013 [P] [US1] Add a Playwright browser test for adding an unreachable URL, displaying repeated submissions in order, rejecting blank input, omitting removal actions, and confirming no request is sent to the submitted feed URL in `tests/RSSFeedReader.E2E.Tests/SubscriptionManagementTests.cs`.

### Implementation for User Story 1

- [X] T014 [US1] Define `Subscription.url` and `Subscription.position` according to their canonical field definitions in `specs/001-subscription-management/data-model.md` in `backend/RSSFeedReader.Api/Models/Subscription.cs`; implement the ordered session-only collection in `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`.
- [X] T015 [US1] Implement `GET /api/subscriptions` and `POST /api/subscriptions` in `backend/RSSFeedReader.Api/Program.cs` to match `specs/001-subscription-management/contracts/openapi.yaml`, including empty-input errors and no URL syntax check or feed request.
- [X] T016 [US1] Implement the frontend subscription API client and explicit API error handling in `frontend/RSSFeedReader.UI/Services/SubscriptionApiClient.cs`.
- [X] T017 [US1] Implement the root subscription-entry form and ordered list in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`, using the API client and preventing blank submissions.
- [X] T018 [US1] Run the API and browser tests in `tests/RSSFeedReader.Api.Tests/SubscriptionsEndpointTests.cs` and `tests/RSSFeedReader.E2E.Tests/SubscriptionManagementTests.cs`; fix failures until both test projects pass.

**Checkpoint**: User Story 1 passes its API and browser acceptance tests independently; no feed operations or persistence have been added.

---

## Phase 4: Polish and Cross-Cutting Concerns

**Purpose**: Verify the MVP against the requirements and constitution without expanding scope.

- [X] T019 Run the local API/UI scenarios in `specs/001-subscription-management/quickstart.md` and correct the guide if the implemented commands or ports differ.
- [X] T020 Review `backend/RSSFeedReader.Api/Program.cs`, `frontend/RSSFeedReader.UI/Services/SubscriptionApiClient.cs`, and `specs/001-subscription-management/spec.md` for exact-origin CORS, absence of feed URL requests, explicit failures, and MVP scope compliance.

---

## Dependencies and Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No prerequisite phase. T001 is required before project creation. T002 and T003 can run in parallel; T004-T007 can run in parallel after T003. T008 waits for the solution and all project files.
- **Foundational (Phase 2)**: Starts after project setup. T009-T011 touch separate backend/frontend files and can proceed in parallel.
- **User Story 1 (Phase 3)**: Starts after Phase 2. T012 and T013 are independent test files and can proceed in parallel; both must be in place before implementation. T014-T017 build the model/store, API, client, and UI in dependency order. T018 runs after the UI is complete.
- **Polish (Phase 4)**: Starts after User Story 1 passes its tests.

### User Story Dependencies

- **User Story 1 (P1)**: Depends only on Setup and Foundational phases; no other user stories exist.

### Task Dependencies

- T001 → T002-T003
- T003 → T004-T007 → T008
- T008 → T009-T011
- T009-T011 → T012-T013
- T012-T013 → T014 → T015 → T016 → T017 → T018
- T019-T020 depend on T018

### Parallel Opportunities

- **Setup**: T002 and T003 use separate root files after T001; T004-T007 use separate project directories after T003.
- **Foundational**: T009, T010, and T011 edit separate backend/frontend files after T008.
- **User Story 1 tests**: T012 and T013 use separate test projects and can be authored together.

## Parallel Example: User Story 1

```text
After Phase 2, author the API and browser tests concurrently:
Task: T012 - tests/RSSFeedReader.Api.Tests/SubscriptionsEndpointTests.cs
Task: T013 - tests/RSSFeedReader.E2E.Tests/SubscriptionManagementTests.cs
```

## Implementation Strategy

### MVP First

1. Complete Setup and Foundational phases.
2. Write the API and browser tests; verify they fail for the unimplemented feature.
3. Implement the ordered in-memory store, API endpoints, client, and page.
4. Run both test projects and the quickstart scenarios.
5. Stop at User Story 1. Do not implement Extended-MVP feed retrieval or post-MVP features.

### Incremental Delivery

User Story 1 is the complete MVP and the only story in this task set. It can be demonstrated independently once the two test projects pass and the quickstart flow is verified.
