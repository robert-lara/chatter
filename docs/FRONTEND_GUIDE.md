# Angular app: how to program

These rules describe how code is organized in this project. They contain no knowledge of the application's domain.

## Directory structure inside `src/app`

```
src/app/
  common/
  environment/
  features/
    <feature-name>/
      components/
      interceptors/
      models/
      pages/
      services/
      utils/
      <feature-name>.route.ts
  app.route.ts
```

- `common/` holds code shared by more than one feature.
- `environment/` holds environment configuration.
- `features/` holds the application, broken down by feature. Each feature is a folder named for the feature in kebab-case.
- Inside a feature folder, files go in the matching subfolder: UI building blocks in `components/`, routed screens in `pages/`, HTTP interceptors in `interceptors/`, data shapes in `models/`, services in `services/`, and helper functions in `utils/`. Create a subfolder only when the feature has something for it.
- Each feature has one route file at its root named `<feature-name>.route.ts`. It exports the feature's routes and nothing else.
- Route files are always named `*.route.ts`, singular, never `*.routes.ts` and never `*.config.ts`. The application's root route file is `src/app/app.route.ts`.
- A feature does not import from another feature's internals. Anything needed by more than one feature moves to `common/`.

## One type per file

Every type has its own file, and the file is named after the type. This applies to components, services, interceptors, guards, pipes, directives, classes, interfaces, enums, type aliases and constants objects. Never put two types in one file and never declare a type inside another type's file.

- Files are named in kebab-case with a suffix that states the kind: `name.component.ts`, `name.service.ts`, `name.interceptor.ts`, `name.model.ts`, `name.enum.ts`, and so on.
- A model, interface or enum used by a component or service is imported from its own file in `models/`, never declared alongside it.
