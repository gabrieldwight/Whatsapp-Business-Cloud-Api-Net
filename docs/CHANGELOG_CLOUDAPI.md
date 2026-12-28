# WhatsApp Cloud API parity audit

**Date of scan:** 2026-12-28
**Detected status:** `UPDATES_DETECTED; MISSING_APIS_FOUND; POSTMAN_COLLECTION_UNVERIFIED`
**Library Graph API version:** `v27.0` (existing default; not version-verified against the two target URLs)
**Latest WhatsApp changelog entry:** May 12, 2026

## Sources and access

- [Meta WhatsApp Cloud API Postman collection](https://www.postman.com/meta/whatsapp-business-platform/collection/wlk6lh4/whatsapp-cloud-api?sideView=agentMode)
- [Meta WhatsApp changelog](https://developers.facebook.com/documentation/business-messaging/whatsapp/changelog)
- [Meta message status webhook reference](https://developers.facebook.com/documentation/business-messaging/whatsapp/webhooks/reference/messages/status)
- [Meta unsupported message webhook reference](https://developers.facebook.com/documentation/business-messaging/whatsapp/webhooks/reference/messages/unsupported)
- [Meta pricing analytics reference](https://developers.facebook.com/documentation/business-messaging/whatsapp/analytics#pricing-analytics)
- [Meta solution access token reference](https://developers.facebook.com/documentation/business-messaging/whatsapp/reference/whatsapp-business-solution/access-token-api)
- [Meta template groups guide](https://developers.facebook.com/documentation/business-messaging/whatsapp/templates/template-groups)

The Postman collection page returned HTTP 200 but only a client-rendered shell without collection items. The public `api.getpostman.com/collections/wlk6lh4` request returned HTTP 401. Collection endpoint inventory, methods, authorization/header definitions, and request/response schemas therefore remain unverified; this audit does not claim complete Postman parity.

The WhatsApp changelog's latest entry is May 12, 2026 and describes pricing and Embedded Signup preview updates, not new Cloud API client endpoints. The current linked analytics reference states that `conversation_analytics` became unavailable beginning November 1, 2026; `pricing_analytics` is the current message pricing breakdown API. The library's existing `v27.0` default was not changed based on these two target sources.

## Endpoint and schema differences

| Endpoint / event | Status | Field or pattern changes |
|---|---|---|
| `GET /{PHONE-NUMBER-ID}` | Modified; implemented previously | Phone-number fields `name_status`, `code_verification_status`, and `official_business_account` are modeled; portfolio messaging-limit fields remain version-gated. |
| `POST /{PHONE-NUMBER-ID}`; `GET/POST /{PHONE-NUMBER-ID}/official_business_account` | Missing; implemented previously | Display-name update and Official Business Account status operations are implemented with their documented request/response models. |
| `POST /{PHONE-NUMBER-ID}/settings`; `POST /{PHONE-NUMBER-ID}/media` | Modified; implemented previously | Call storage configuration and optional multipart `ttl_minutes` are represented. |
| `user_preferences` webhook | Missing; implemented previously | Preference payload supports `wa_id`, optional business-scoped IDs, `detail`, `category`, `value`, and numeric `timestamp`. |
| `messages` status webhook | Modified; implemented in this scan | Added `recipient_user_id` and `recipient_parent_user_id` mappings, corrected the parent-user JSON field name, and added optional pricing `subtype` across the status response models. |
| Unsupported `messages` webhook | Modified; implemented in this scan | Added `errors[].error_data.details`; the existing `unsupported.type` model already accepts the actual unsupported message type. |
| `GET /{WABA-ID}?fields=pricing_analytics...` | Missing; implemented in this scan | Added synchronous and asynchronous client methods, filters for phone numbers, countries, metric/pricing types and categories, dimensions, and response fields including `tier`, `volume`, and `cost`. |
| `GET /{WABA-ID}?fields=conversation_analytics...` | Deprecated; retained with obsolete notices | Meta says this field became unavailable on November 1, 2026. Existing methods remain for source compatibility; use the new pricing analytics methods for message price/volume reporting. |
| `GET /{SOLUTION-ID}/access_token?business_id=...` | Missing; implemented in this scan | Added the Multi-Partner Solution token operation with required `business_id` query parameter, bearer authorization, and `access_token`/`expires_at` response. |
| `GET/POST /{WABA-ID}/template_groups`, `GET/POST/DELETE /{TEMPLATE-GROUP-ID}` | Missing; implemented in this scan | Added strongly typed create, list, get, update, and delete methods with documented bearer authorization and JSON payload/response models. Group analytics remains a separate endpoint with a confirmed reference not yet included in this implementation. |
| `POST /{WABA-ID}/set_solution_migration_intent` | Missing; report only | The changelog identifies the `app_id` parameter, but the operation's full request/response schema could not be retrieved from the official reference. No request model was guessed. |

## Confirmed updates already supported

- **May 12, 2026:** Pricing policy and Embedded Signup preview changes; no new Cloud API client operation was identified.
- **October 8, 2025:** Portfolio messaging-limit fields and the conditional status `conversation` object are represented in the existing models and version-gated endpoint selection.
- **October 16, 2025:** Incoming media webhook `url` fields and the outgoing audio `voice` option are represented.
- **October 20, 2025:** `ctwa_clid` is optional in incoming ad-click webhook data.
- **November 3, 2025:** The status string accepts `played`, and unsupported message types are represented as open strings.
- **February 14, 2025:** Template Group create, list, get, update, and delete operations are implemented with documented request and response models.
- **November 18, 2024:** `user_preferences` webhook payload support is already present.
- **September 8, 2025:** Call Permissions Request message types are already present.
- **July 25, 2025:** Tap-target URL override request support is already present.
- **December 3, 2025:** Coupon code length is unconstrained by the existing string model; no client change was needed.
- **December 8, 2025:** Portfolio pacing is documented as a delivery batching mechanism, but the changelog does not provide a client request/response schema to implement.

## Scope and validation boundary

Pricing policy, rate-card, Embedded Signup-only, and Marketing Messages API changes are not treated as Cloud API client endpoints. The Postman collection inventory and its authorization/header/schema parity must be repeated after the collection can be exported or accessed with authorized API credentials. Template group analytics and solution migration-intent operations remain explicitly bounded: template group CRUD is implemented, while group analytics and migration-intent schemas were not added beyond the verified data available from their official references.
