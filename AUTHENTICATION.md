# Eato API

This standalone service contains authentication, shared API response/error handling, and generic map integrations. It excludes trip, itinerary, map-suggestion, and places-along-a-trip features.

## Configuration

Configure secrets outside source control:

- `ConnectionStrings__DefaultConnection`: PostgreSQL connection string
- `Jwt__Key`: a long random signing key
- `EmailSettings__SmtpServer`, `EmailSettings__Port`, `EmailSettings__SenderName`, `EmailSettings__SenderEmail`, `EmailSettings__Username`, and `EmailSettings__AppPassword`
- `GoogleMaps__ApiKey` (or `GOOGLE_MAPS_API_KEY`): Google Maps Platform key with the required Weather, Routes, and Places API access
- `GoogleMaps__PlacesTextSearchFieldMask` (optional): defaults to a limited place-result field mask

The legacy `DB_HOST`, `DB_NAME`, `DB_USER`, and `DB_PASSWORD` environment variables are also supported. Use .NET user-secrets for local development or your deployment secret store in hosted environments.

## Authentication endpoints

- `GET /api/v1/auth/ping`
- `POST /api/v1/auth/register` — create an unverified account and send an OTP
- `POST /api/v1/auth/verifyemail` — verify the OTP and issue access/refresh tokens
- `POST /api/v1/auth/login` — authenticate and issue access/refresh tokens
- `POST /api/v1/auth/refresh` — validate and rotate a refresh token
- `POST /api/v1/auth/logout` — revoke one session or all of the current user's sessions (JWT required)

Access tokens default to 15 minutes; refresh tokens default to 14 days. Refresh tokens are stored as SHA-256 hashes and rotated on successful refresh.

## Generic map endpoints

- `GET /api/v1/map/ping`
- `GET /api/v1/map/weather/current`
- `POST /api/v1/map/routes` — compute a map route
- `GET /api/v1/map/places/search` — autocomplete
- `POST /api/v1/map/places/text-search`
- `POST /api/v1/map/places/details`
- `GET /api/v1/map/places/{placeId}/photos`
- `GET /api/v1/map/places/photo`

Map endpoints require a valid access token and a configured Google Maps API key.

## Database migration

The `Migrations` directory contains the PostgreSQL auth schema only: statuses, user roles, users, subscriptions, email verification tokens, and refresh tokens. Map integrations do not add database tables. Apply the migration with `dotnet ef database update`, or set `RunMigration` to `true` to apply migrations and seed the auth status/role rows at application startup.

## Local run

Set database, JWT, SMTP, and Google Maps settings, then run `dotnet run --project Eato.Api.csproj`. OpenAPI is available in Development.