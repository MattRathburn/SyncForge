Vertical-slice guidelines (server-side)

- Each feature (vertical slice) is a folder containing everything it needs: DTOs, Commands, Queries, Handlers, Validators, and Endpoints.
- Keep feature folders isolated from each other; shared concerns live in Shared or Infrastructure projects.
- Prefer small classes and single responsibility.
- Tests should co-locate under a Tests folder with the feature (or in a test project mirroring the structure).
- Follow .editorconfig for coding conventions and Naming rules.
