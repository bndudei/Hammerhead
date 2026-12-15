# Hammerhead Woodworking

The Hammerhead Woodworking site is a full-stack portfolio app for a custom woodworking business. It shows completed projects with images, details, status labels, and tags, and includes an admin area for managing all of it.


https://github.com/user-attachments/assets/1f2fa434-be5b-4d91-acf0-a1be3e656c24


## Tech stack

| Layer | Technology |
|-------|------------|
| Frontend | Vue 3, TypeScript, Vite, Pinia, Vue Router |
| UI | PrimeVue, Tailwind CSS 4 |
| Backend | ASP.NET Core Web API (C#) |
| Data | Entity Framework Core, SQLite |
| API contract | OpenAPI/Swagger via NSwag, with a generated TypeScript client |

## Features

- **Public portfolio:** browse project cards with images, status badges, and tags.
- **Filtering:** search by name or description, filter by status and by multiple tags (with per-tag counts), and sort.
- **Admin area:** full CRUD for projects, plus management pages for statuses, tags, and images.
- **Role-based access:** write endpoints require an `Admin` role. Users see the public site, and admins see an extra Admin menu.
- **Image handling:** uploads with request-size limits, image inspection on upload, and images served through the API
- **Consistent errors:** a global exception handler returns standard `ProblemDetails` responses.

## Screenshots

### Home page and admin toggle
The home page has a hero section and a featured project. The **User / Admin** switch in the top right changes the demo role. Switching to Admin reveals the **Admin** menu in the navbar.

![Home page with admin toggle highlighted](docs/screenshots/HomePageAdminHighlights.png)

### Portfolio filtering
The portfolio page combines text search, a **Sold** status filter, and a tag multi-select (Walnut, White Oak, Live Edge, Epoxy, and others). The result count updates live. This view shows 3 of 8 projects.

![Portfolio page with filters highlighted](docs/screenshots/PortfolioPageFilterHighlights.png)

### Admin project management
In Admin mode, the Projects page lists every project, including ones marked **Not Listed**. Each row has edit and delete actions, and **Add New** creates a project. The Admin menu also links to Statuses, Tags, and Images.

![Admin projects table with CRUD controls highlighted](docs/screenshots/AdminProjectCrudView.png)

### Edit project modal
Editing a project opens a modal with required-field validation for name and status. It also has a description field and a tag multi-select.

![Edit project modal](docs/screenshots/AdminProjectEditModal.png)

## Architecture

```
Hammerhead.slnx
├── Hammerhead.Server/          ASP.NET Core API
│   ├── Controllers/            ProjectController (projects, images, statuses, tags)
│   ├── Services/               IProjectService / ProjectService (business logic)
│   ├── Entities/               Project, Image, Status, Tag, ProjectTagRelation
│   ├── DTOs/                   Request/response models
│   ├── Data/                   EF Core DbContext and SQLite database
│   ├── Authentication/         Demo header authentication handler
│   ├── Middleware/             Global API exception handler
│   ├── Helpers/                Image validation (ImageHelper)
│   └── nswag.json              API client generation config
├── hammerhead.client/          Vue 3 + TypeScript SPA
│   └── src/
│       ├── api/
│       ├── components/
│       ├── pages/
│       ├── stores/
│       └── router.ts
└── Hammerhead.Server.Tests/    Test project
```

### How the pieces connect

1. The controller handles HTTP, routing, and authorization, and delegates to `ProjectService`.
2. `ProjectService` uses EF Core to query and update SQLite. Projects and tags are linked through the `ProjectTagRelation` join entity (many-to-many).
3. The API exposes an OpenAPI document (Swagger UI in development). NSwag generates the TypeScript client from it, so the frontend calls the API through typed methods instead of hand-written fetch calls.
4. Pinia stores hold the portfolio data and the current demo role on the client.

### Technical decisions

- **Service layer and DTOs:** controllers stay thin, and entities are not sent directly.
- **Typed API contract:** via a regenerated client.
- **Explicit API behavior:** every endpoint declares its response types (`ProducesResponseType`), which feeds accurate OpenAPI docs and generated client types.
- **Authorization policy:** a `PortfolioAdmin` policy guards every create, update, and delete endpoint.
- **Image safety:** uploads are size-limited and inspected before storage.
- **CORS:** locked to the local client origins.

### Demo authentication

This project uses a demo-only role switch. The client sends an `X-Demo-Role` header (`Admin` or `User`), and the API maps it to a role. This lets reviewers try the admin features without accounts, but the header is caller-controlled, so it is **not** real authentication. A production deployment would replace it.

## API overview

All routes are under `/api/projects`. Read endpoints are public. Write endpoints require the Admin role.

| Resource | Endpoints |
|----------|-----------|
| Projects | `GET /`, `GET /{id}`, `POST /`, `PUT /{id}`, `DELETE /{id}` |
| Images | `GET /{projectId}/images`, `GET .../{imageId}`, `GET .../{imageId}/content`, `POST`, `PATCH`, `DELETE` |
| Statuses | `GET /statuses`, `GET /statuses/{id}`, `POST`, `PUT`, `DELETE` |
| Tags | `GET /tags`, `GET /tags/{id}`, `POST`, `PUT`, `DELETE` |
| Project tags | `PUT /{projectId}/tags` (replaces a project's tag set) |

## Getting started

**Requirements:** .NET SDK, and Node.js `^22.18.0` or `>=24.12.0`.

```bash
git clone https://github.com/bndudei/Hammerhead.git
cd Hammerhead

# Frontend dependencies
cd hammerhead.client
npm install
cd ..

# Run the API (serves the SPA via the Vite proxy in Visual Studio)
cd Hammerhead.Server
dotnet run
```

You can also open `Hammerhead.slnx` in Visual Studio and run the `Hammerhead.Server` project. To run the client on its own, use `npm run dev` in `hammerhead.client`.

The SQLite database (`Hammerhead.Server/Data/Hammerhead.db`) is included, so the sample projects are there on first run. In development, Swagger UI is available on the API's `/swagger` route. Choose the `DemoHeader` option and enter `Admin` to test protected endpoints.

## Notes

Photos shown are from real woodworking projects I produced.

