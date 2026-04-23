Vertical-slice feature template

Structure:
- <FeatureName>
  - Commands/
  - Queries/
  - DTOs/
  - Validators/
  - Endpoints/
  - Tests/

Guidelines:
- Each feature owns its handlers, DTOs and endpoints.
- Keep features small and single-responsibility.
- Put authorization, validation and mapping close to the feature.
