# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project: TaskFlow API

**Purpose**: Educational baseline for Day 1 of the Claude Code programme. A small REST API that teaches developers how to configure and use Claude Code effectively.

**Tech stack**: Node 20 + TypeScript + Express 4 + Jest (in-memory data store, no database).

## Commands

```bash
npm ci                 # Install exact dependency versions
npm run dev            # Run dev server (ts-node, watches changes)
npm build              # Compile TypeScript → dist/
npm start              # Run compiled dist/index.js
npm test               # Run full test suite via Jest
npm run test:cov       # Run tests + coverage report
npm run lint           # Run ESLint on src/
```

## Architecture

### Layering (strict)
Routes → Services → Repo. Routes are HTTP handlers (`src/routes/`), services contain business logic (`src/services/`), repo is the data access layer (`src/repo/`). Routes never read/write data directly; they delegate to services.

### Request flow
1. **Validation**: Routes validate input using helpers from `src/util/validate.ts` (e.g. `requireString()`, `requireISODate()`). Invalid input throws `ValidationError`.
2. **Authorization**: Protected routes require Bearer token via `requireAuth()` middleware in `src/routes/auth.ts`. Hardcoded tokens for training: `token-u1`, `token-u2`, `token-u3` (map to user IDs).
3. **Service call**: Route calls service method (e.g. `taskService.getById(userId, taskId)`). Services check ownership and apply business rules.
4. **Response envelope**: All responses use consistent shape: `{data: {...}}` for success, `{error: {code, message, details}}` for errors. Code is a snake_case string (e.g. `UNAUTHENTICATED`, `VALIDATION_ERROR`).

### Data model

**User** (`src/repo/taskRepo.ts`):
- Fields: `id` (string), `name`, `email`
- Fixtures: Ada (u1), Grace (u2), Alan (u3) — loaded from `FIXTURE_ANCHOR` (2026-06-15T12:00:00Z)

**Task** (`src/repo/taskRepo.ts`):
- Fields: `id`, `userId` (owner), `title`, `description`, `status`, `dueDate` (ISO string), `cost` (number), `createdAt`
- Status lifecycle: `open` → `in_progress` → `done`
- 25 task fixtures, pre-loaded in repo

### Key conventions

- **Input validation**: `require*()` helpers in `src/util/validate.ts` — use them before passing to services. They throw `ValidationError` on mismatch.
- **Error codes**: UNAUTHENTICATED, AUTHORIZATION_ERROR, VALIDATION_ERROR, NOT_FOUND, CONFLICT. Use existing codes; don't invent new ones.
- **Date handling**: All dates are ISO 8601 strings. Utilities in `src/util/dates.ts` compute `isOverdue()`, `daysUntil()`, `formatDueIn()`.
- **Currency**: Amounts stored as numbers (not cents). Format with `src/util/money.ts`.
- **Pagination**: Supported via `page` (1-indexed) and `size` query params. Validators: `requireNumber({min: 1})` and `requireNumber({min: 1, max: 100})`.

## Tests & Known Failures

**Run**: `npm test` (Jest discovers `tests/**/*.test.ts`).

**Expected on a fresh clone**: 3 test files fail intentionally (seeded defects for Day 3 of the programme). Do not fix them — they are part of the course curriculum.

**Snapshot tests** (`tests/reportBuilder.characterization.test.ts`): Characterization tests for legacy `src/legacy/reportBuilder.ts`. Update snapshots only if the underlying logic changes and you've verified the output is correct. Snapshots live in `tests/__snapshots__/`.

## Important Boundaries

- **Do not touch `src/repo/taskRepo.ts` directly from routes** — all data access must go through services.
- **Task timestamps are anchored to `FIXTURE_ANCHOR` (2026-06-15T12:00:00Z)** for reproducible tests. When adding tests, use ISO dates relative to this anchor.
- **Permission model for Claude Code**: This training repo uses hardcoded Bearer tokens (`token-u1`, etc.) for simplicity. Do not store secrets in code — in production, use environment variables or external auth services.

## Routes

| Method | Path | Auth | Purpose | Notes |
|--------|------|------|---------|-------|
| GET | `/health` | None | Health check | Returns `{ok: true}` |
| GET | `/tasks` | Required | List user's tasks | Query: `page`, `size` (pagination) |
| GET | `/tasks/:id` | Required | Get single task | Checks ownership (404 if not owned) |
| POST | `/tasks` | Required | Create task | Body: `{title, description?, status?, dueDate?, cost?}` |
| PATCH | `/tasks/:id` | Required | Update task | Partial update, checks ownership |
| POST | `/tasks/:id/complete` | Required | Mark task done | Sets `status = 'done'` |
| GET | `/users` | None | List all users | Returns fixture users |
| GET | `/users/:id` | None | Get single user | |
| POST | `/users` | None | Create user | Body: `{name, email}`, generates ID |
| PATCH | `/users/:id` | None | Update user | Partial update |
| DELETE | `/users/:id` | None | Delete user | Hard delete |

## Where to Add New Endpoints

1. **Read-only (GET)**: Add route to `src/routes/tasks.ts` or `src/routes/users.ts`, call appropriate service method.
2. **Mutations (POST/PATCH/DELETE)**: Same as above, but service method modifies data via repo.
3. **New validation rules**: Add to `src/util/validate.ts` as a new `requireX()` helper.
4. **New business logic**: Add to `src/services/taskService.ts` or `src/services/userService.ts`.
5. **Tests**: Create a new file `tests/<feature>.test.ts` or add to existing `tests/routes.test.ts`.

## ESLint & Formatting

- Run `npm run lint` before committing.
- Unused variables: prefix with `_` to suppress warnings (e.g. `_unused`).
- No auto-fix; resolve manually or in `.eslintrc.mjs` if a rule is too strict.
