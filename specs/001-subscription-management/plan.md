# Implementation Plan: RSS Feed Subscription Management

**Branch**: `001-subscription-management` | **Date**: 2026-11-28 | **Spec**: [spec.md](spec.md)

**Input**: MVP scope from the stakeholder documents and the selected feature in `spec.md`.

## Summary

Deliver the documented local subscription-management MVP: a user submits feed URL text
and sees it appear in an ordered list. Use the stakeholder-selected ASP.NET Core Web API
and Blazor WebAssembly split, with session-only subscription state. The API does not
fetch or parse feeds. The implementation uses separate backend, frontend, and test
projects in the stakeholder-selected layout.

## Technical Context

**Language/Version**: C# / .NET 10 LTS. `global.json` requests SDK 10.0.100 with `latestFeature` roll-forward; SDK 10.0.404 is installed in the user profile.

**Primary Dependencies**: ASP.NET Core Minimal APIs; Blazor WebAssembly; xUnit and Playwright for .NET tests.

**Storage**: Ordered in-process subscription collection; cleared when the application session ends.

**Testing**: xUnit for focused API tests and ASP.NET Core in-memory integration tests; Playwright for .NET for the browser-to-API acceptance path; see [quickstart.md](quickstart.md).

**Target Platform**: Local browser application on Windows, macOS, and Linux.

**Project Type**: Web application with separate backend and frontend projects.

**Performance Goals**: A successful submission is visible before the user's next action. No feed network request is made.

**Constraints**: Single local user; no feed retrieval, parsing, persistent storage, removal, or background polling. Keep API CORS restricted to the configured local frontend origins and keep the API base URL in frontend configuration. The .NET 10 SDK must be installed before build/test because the host currently has only .NET 9, which is out of support.

**Scale/Scope**: One local user's manually added subscription list; no multi-user or large-scale availability target.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **Security and Privacy by Default**: PASS. The MVP records URL text but does not dereference it; do not commit secrets; allow only configured local frontend origins.
- **Maintainable Architecture**: PASS. Keep subscription entry/display in the Blazor client and subscription operations/state in the Web API.
- **Verified Quality**: PASS. Cover add/list and invalid-empty-input behavior with focused tests and verify the configured browser-to-API path.
- **MVP Scope Discipline**: PASS. Implement add and list only, with session-only state and no feed operations.
- **Incremental, Integrated Delivery**: PASS. Verify the API base URL, local CORS origins, and browser-visible list update.
- **Gate result**: No constitution violations; no complexity exception is required.

## Project Structure

### Documentation (this feature)

```text
specs/001-subscription-management/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── openapi.yaml
└── checklists/
    └── requirements.md
```

### Source Code

```text
backend/
└── RSSFeedReader.Api/
    ├── Program.cs
    └── Services/
        └── SubscriptionStore.cs
frontend/
└── RSSFeedReader.UI/
    ├── Pages/
    ├── Layout/
    ├── Services/
    └── wwwroot/
tests/
├── RSSFeedReader.Api.Tests/
└── RSSFeedReader.E2E.Tests/
```

**Structure Decision**: Use the backend/frontend project locations and project names
documented in [TechStack.md](../../stakeholder-documents/TechStack.md). Use Minimal APIs
for the small backend surface and keep the in-memory collection behind the subscription operations.
The API test project covers request behavior; the end-to-end project verifies the browser
flow. Do not introduce a database, background worker, or feed parser for this MVP.

## Complexity Tracking

No constitution violations require justification.
