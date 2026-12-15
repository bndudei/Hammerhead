This file explains how Visual Studio created the project.

The following tools were used to generate this project:
- create-vite

The following steps were used to generate this project:
- Create vue project with create-vite: `npm init --yes vue@latest "hammerhead.client" -- --eslint  --typescript `.
- Update `vite.config.ts` to set up proxying and certs.
- Add `@type/node` for `vite.config.js` typing.
- Update `HelloWorld` component to fetch and display weather information.
- Add `shims-vue.d.ts` for basic types.
- Create project file (`hammerhead.client.esproj`).
- Create `launch.json` to enable debugging.
- Add project to solution.
- Update proxy endpoint to be the backend server endpoint.
- Add project to the startup projects list.
- Write this file.

## UI
- Applied the Walnut & Linen presentation to the existing admin CRUD pages.

## Portfolio
- Added the public portfolio grid, URL-synced filters, project detail pages, and keyboard-accessible image gallery.

## UI
- Added public Home and Contact pages with shared site configuration and button styles.
- Fixed mobile navigation overflow, footer button styling, and portfolio project deep links.
