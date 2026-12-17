# ADR 0004: Duende IdentityServer, with the BFF inside the monolith

- **Status:** Accepted
- **Date:** 2026-10-07 (Duende); 2026-10-13 (BFF design)

## Context

The app stores health data, so login must be "gold standard, self-hosted, minimal vendor reliance". Clients: Angular in the browser (V1), React Native on the phone (later). Tokens held in the browser are exposed to XSS; current OAuth guidance for browser apps recommends a BFF. There is one backend (ADR 0001). Learning how login and sessions work underneath is also a goal of this project.

## Decision

- **Duende IdentityServer Community Edition + ASP.NET Core Identity** as the login server (OAuth 2.0 / OpenID Connect), with passkeys, Google login, PAR-Q+ and 18+ at sign-up.
- **The monolith is the BFF**, built from Microsoft's standard parts (OIDC handler + cookie session + anti-forgery header). Angular is served from the same origin. No tokens in the browser.
  - **Phase A (first slice):** hardened cookie (`__Host-`, HttpOnly, SameSite, sliding + absolute expiry); server-side sessions in Postgres (cookie = opaque ID, instant revocation); security test suite (no token reaches the browser, missing CSRF header rejected, revoked session rejected).
  - **Phase B (before the beta):** "where you're logged in" page + revoke; back-channel logout.
- The phone app uses Authorization Code + PKCE, tokens in Keychain / Keystore, rotating refresh tokens.
- Third-party tokens (COROS, Polar) are encrypted with ASP.NET Core Data Protection, the same key ring as the cookie (ADR 0006).

**How login works** (example: Ana)

```
LOGIN (once)
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 1. ANA'S BROWSER        │ redirect │ 2. IDENTITY (Duende)    │   code   │ 3. API (the BFF)        │   save   │ 4. POSTGRES             │
│ clicks "Login"          │─────────►│ checks her: passkey,    │─────────►│ swaps the code for      │─────────►│ saves the session:      │
│                         │          │ password or Google      │          │ tokens and keeps them   │          │ abc → user 42           │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
             ▲                                                                         │
             ╰── 5. cookie with only the session ID: abc (no tokens) ──────────────────╯

EVERY REQUEST AFTER
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 6. ANA'S BROWSER        │   GET    │ 7. API (the BFF)        │ look up  │ 8. POSTGRES             │  answer  │ 9. API (the BFF)        │
│ asks for Today:         │─────────►│ whose session           │─────────►│ abc → user 42,          │─────────►│ yes → Ana's Today       │
│ cookie abc + X-CSRF     │          │ is abc?                 │          │ still valid?            │          │ no  → 401, login again  │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
```

- **Duende IdentityServer** (a ready-made .NET login server) checks who Ana is.
- **The cookie** (small data the browser sends with each request) holds only the ID `abc`. JavaScript can't read it.
- **X-CSRF** (a header that proves the request comes from our page) blocks other sites from using Ana's cookie.

## Alternatives considered

| Option | Why not |
|---|---|
| OpenIddict | Free forever (Apache 2.0) and teaches more internals, but slower to build. Kept as the fallback |
| Keycloak | Configured, not built: we would learn less about how login works; Java, ~512 MB+ RAM |
| Auth0 / hosted login | Cost and vendor reliance for health data |
| Duende.BFF library | Licence question; its main value (remote APIs + token refresh) isn't needed with one backend. Fallback if our own BFF fails a security review |
| YARP as the BFF now | A proxy with nothing to proxy to; still needs the login/cookie code |

## Consequences

- ✅ The .NET standard (used in eShop), fast to working login; sessions, revocation and CSRF get their own tests.
- ✅ No licence question for the BFF; we own the core.
- ❌ Duende CE is free only under $1M revenue and $3M access to capital; production needs a free licence key: a vendor dependency (checked 2026-12-17). Terms re-checked at setup.
- ❌ ~100–150 lines of security-sensitive own code; mitigated by the Phase A test suite.

## Revisit when

- Revenue near $1M/year or Duende licence terms change → paid licence or OpenIddict.
- First extracted service or a mobile gateway → YARP in front of the BFF (the cookie contract stays the same). A second API copy alone doesn't need YARP: Caddy balances the copies, and the sessions and Data Protection keys are already shared in Postgres (ADR 0007).
