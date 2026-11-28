# Data Model: RSS Feed Subscription Management

## Subscription

Represents one URL submitted by the local user and displayed in the subscription list.

| Field | Type | Rules |
|---|---|---|
| url | String | Must contain non-whitespace text. URL syntax and reachability are not checked. Preserve the submitted value for display. |
| position | Integer | Assigned by insertion order; entries are displayed in ascending order. |

### Relationships and lifecycle

- The application session owns an ordered collection of subscriptions.
- Repeated URL values are separate entries; URL is not a unique key.
- The collection is empty at the start of a new application session and is discarded when that session ends.
- There are no feed items or other entities in this MVP.
