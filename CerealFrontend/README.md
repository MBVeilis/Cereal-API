# Cereal Shelf

A React + TypeScript frontend for the Cereal API. Browse the cereal shelf without signing in, or log in with the backend's JWT credentials to manage cereals.

## Run locally

1. Start the backend using its `https` launch profile (default: `https://localhost:7260`).
2. From this folder, run `npm install` once and then `npm run dev`.
3. Sign in with the username and password configured in the backend's `Jwt` user-secrets.

The Vite development server proxies `/api` requests to `https://localhost:7260`, avoiding the backend's HTTP-to-HTTPS redirect and browser CORS errors. The local development certificate is accepted by the proxy. To use a different backend address, set `VITE_API_PROXY_TARGET` before starting Vite.

For a deployed frontend, set `VITE_API_BASE_URL` to the backend API base URL (for example, `https://api.example.com/api`) when building. The API must allow the deployed frontend's origin.

Guest mode only uses the public cereal list/filter, detail, image, and database-health endpoints. Signed-in permissions come from the JWT role claim: `User` can browse, `Editor` can create/update/delete cereals, and `Admin` can also import CSV and manage users. Credentials are sent to the backend for validation and are not stored in the frontend; JWTs are kept in tab-scoped `sessionStorage`.

Styles are colocated with their UI components under `src/components/` and `src/features/`; `src/App.css` contains only the page-level layout.

Vitest uses jsdom and React Testing Library. Component tests live beside their components as `*.test.tsx` files.

## Available scripts

- `npm run dev` — start the Vite development server
- `npm run build` — type-check and create a production build
- `npm run lint` — run ESLint
- `npm test` — run the test suite once
- `npm run test:watch` — run tests in watch mode
- `npm run preview` — preview the production build
