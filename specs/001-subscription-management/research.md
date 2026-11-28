# Research: RSS Feed Subscription Management

## Runtime and support lifecycle

**Decision**: Target .NET 10 LTS and install its SDK before implementation/building.

**Rationale**: Microsoft's support policy lists .NET 10 as active LTS through November
14, 2028, while .NET 9 is out of support as of November 10, 2026. The development host
originally had only SDK 9.0.320; SDK 10.0.404 was installed in the user profile during
implementation, and `global.json` pins the project to the .NET 10 feature band.

**Alternatives considered**: .NET 11 is the newest release as of this plan date, but is
an STS release; .NET 10 LTS better fits a new, maintainable project with a longer support
window. Retargeting .NET 9 would use the installed SDK but would start on an unsupported
release.

Source: [Microsoft .NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
(updated November 10, 2026).

## Backend API shape

**Decision**: Use ASP.NET Core Minimal APIs for the two subscription endpoints.

**Rationale**: The project is a new, small API with only add/list behavior. Microsoft
recommends Minimal APIs for new HTTP API projects; they avoid unnecessary controller
scaffolding while supporting the needed request and response behavior.

**Alternatives considered**: Controller-based APIs remain supported and are suited to
larger applications or projects needing MVC-specific features. The MVP has neither need.

Source: [ASP.NET Core APIs overview](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/apis?view=aspnetcore-10.0)
(updated November 2, 2026).

## Blazor WebAssembly and API boundary

**Decision**: Keep the stakeholder-selected Blazor WebAssembly UI separate from the
ASP.NET Core API. The UI calls only the local subscription API; it never contacts feed
URLs. Keep the API base URL configurable and limit CORS to the documented local frontend
origins.

**Rationale**: Blazor WebAssembly runs the client app in the browser, which makes the
browser-to-API origin boundary relevant. ASP.NET Core documentation notes CORS relaxes
the same-origin policy and permits explicit allow/deny decisions, so the project must
allow only the intended local origins rather than treat CORS as a security feature.

**Alternatives considered**: Serving the UI and API from one origin could remove the
cross-origin requirement, but the stakeholder documents specify separate local ports.
Changing hosting topology is outside this MVP.

Sources:

- [Host and deploy Blazor WebAssembly](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/webassembly/?view=aspnetcore-10.0)
(updated November 4, 2026).
- [Enable CORS in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-10.0)
(updated November 16, 2026).
- Project-specific ports and responsibilities: [TechStack.md](../../stakeholder-documents/TechStack.md).

## Testing approach

**Decision**: Use xUnit for focused API tests and ASP.NET Core integration tests using
the in-memory test server. Add one Playwright for .NET end-to-end scenario to verify the
browser UI and API work together; keep the quickstart as a manual diagnostic guide.

**Rationale**: The stakeholder stack document names xUnit. Microsoft's integration-test
guidance describes using a test host and in-memory server, and specifically recommends
Playwright for testing single-page applications. The single end-to-end case covers the
constitution's API/UI integration expectation without expanding into a broad browser
test suite.

**Alternatives considered**: Manual-only UI checks are simpler but do not protect the
cross-origin browser/API integration from regressions. A large UI unit-test suite is
unnecessary for this single-flow MVP.

Source: [Integration tests in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0)
(updated November 3, 2026).

## Subscription state

**Decision**: Keep an ordered collection in the running API process for this MVP; clear
it on restart. Do not fetch, parse, or persist feed content.

**Rationale**: This exactly matches the stakeholder MVP requirements and avoids adding a
database, background service, or feed parser before they are in scope.

**Alternatives considered**: Persistent storage and feed fetching are explicitly deferred
to later phases. No additional storage dependency is warranted.
