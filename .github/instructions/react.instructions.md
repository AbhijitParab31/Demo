---
applyTo: 'web/**'
---
<!-- About this file: Instructions for the React page only. The applyTo pattern above means Copilot uses them only for files under web/. -->
# React rules
- Function components only, TypeScript strict.
- Every call to the API lives in `web/src/api.ts`. Components never call `fetch`.
- Every view that loads data shows a loading, an error and a data state.
- Keys are stable ids, never the array index.
- Never use `dangerouslySetInnerHTML`. Render text as text.
- Tests use Vitest and Testing Library and find elements by role, label or text.
