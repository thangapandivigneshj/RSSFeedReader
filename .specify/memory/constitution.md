<!--
Sync Impact Report
Version change: uninitialized → 1.0.0 (initial project constitution)
Modified principles: template placeholders → I. Security and Privacy by Default; II. Maintainable Architecture; III. Verified Quality; IV. MVP Scope Discipline; V. Incremental, Integrated Delivery
Added sections: Project Constraints; Development Workflow
Removed sections: none
Follow-up TODO: confirm the original ratification date.
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security and Privacy by Default
Keep the MVP local and avoid network access for feed retrieval; it only records the URL
provided by the user. Do not commit credentials or secrets. Configure cross-origin access
only for the intended local frontend origins. Before adding feed retrieval or rendering,
define and test protections for untrusted URLs and feed content; never render feed HTML
without sanitization. These rules limit exposure as the application grows beyond its
offline subscription-list scope.

### II. Maintainable Architecture
Keep the Blazor WebAssembly frontend responsible for subscription entry and display, and
the ASP.NET Core Web API responsible for subscription operations and data. Keep code
focused, use clear names and existing project patterns, and avoid dependencies or
abstractions that do not serve an approved requirement. Changes to API contracts must
keep their callers consistent.

### III. Verified Quality
Every change MUST build and pass the relevant tests before it is considered complete.
Add focused tests for new or changed behavior, including API/UI integration when a
change crosses that boundary. Handle failures explicitly and give users clear feedback;
do not hide errors behind success-shaped results. Keep code readable and remove
unnecessary duplication when changing related code.

### IV. MVP Scope Discipline
The MVP MUST support adding a subscription URL and displaying the updated subscription
list. Keep subscriptions in memory and accept the supplied URL without validation, as
specified for this proof of concept. Do not add feed fetching, parsing, persistence,
removal, or background polling to the MVP. Treat these as separate, explicitly scoped
future work so the first release remains small and demonstrable.

### V. Incremental, Integrated Delivery
Deliver only behavior defined for the current phase: subscription management for the MVP,
then manual feed refresh and title/link display for the Extended-MVP when separately
approved. Verify the running frontend can reach the backend using the configured API URL
and allowed local CORS origins. Keep configuration out of hard-coded call sites so
development ports can be changed consistently.

## Project Constraints

- The application is a single-user, locally run proof of concept, developed and tested on
  Windows, macOS, and Linux.
- The chosen stack is an ASP.NET Core Web API backend and a Blazor WebAssembly frontend.
- MVP subscription storage is in memory and is lost when the application stops.
- Feed retrieval and parsing are outside MVP scope. The Extended-MVP uses manual refresh
  and basic RSS/Atom parsing; it does not introduce automatic polling.
- Future capabilities such as persistence, feed removal, and read/unread tracking require
  separate scope and verification before implementation.

## Development Workflow

- Before implementation, confirm that the change belongs to the current project phase and
  identify its observable behavior.
- For UI work, check that only the intended page owns the root route and remove template
  demo routes that conflict with it.
- Before completion, build and run relevant tests. For end-to-end or configuration
  changes, verify the backend and frontend start, the configured API URL is correct, and
  CORS permits the intended frontend origin.
- Review changes for secret exposure, unhandled failures, unintended scope expansion, and
  consistency with the stakeholder documents.

## Governance

This constitution governs project decisions and supersedes conflicting development
practices. Amendments MUST be made in a reviewed change that states the reason and impact
on existing requirements or implementation. Reviewers MUST check proposed work for
compliance with these principles and document any necessary exception and its rationale.

Use semantic versioning for this constitution: MAJOR for incompatible principle or
governance changes, MINOR for new principles or materially expanded requirements, and
PATCH for clarifications and non-semantic corrections. Update the version and amendment
date with every approved change. A change that conflicts with a principle MUST amend the
constitution or explicitly record an approved exception before implementation.

**Version**: 1.0.0 | **Ratified**: TODO(RATIFICATION_DATE): original adoption date unknown | **Last Amended**: 2026-11-28
