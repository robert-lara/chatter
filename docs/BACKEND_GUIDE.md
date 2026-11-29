# .NET Web API: how to program

These rules describe how code is written in this project. They contain no knowledge of the application's domain.

The guiding sources are Clean Code (Robert C. Martin) and Code Complete (Steve McConnell). Their principles are written out below as rules to follow, not as references.

## Hard rules

1. Do not write code comments of any kind. No `//`, no `/* */`, no `///` XML documentation, no `#region`, no `TODO` or `FIXME` notes, and no commented-out code. If code needs a comment to be understood, rename it or extract a method until it does not.
2. Every type has its own file, and the file is named exactly after the type. This applies to classes, records, interfaces, enums, exceptions, commands, queries, handlers, DTOs, validators and Entity Framework configurations. Never put two types in one file and never nest a type inside another.
3. Dependencies point inward only, as described in the architecture section. An inner layer never references an outer one.
4. Writes go through commands and reads go through queries. Never mix the two.

## Architecture: onion

The solution is split into one project per layer.

- **Domain** is the center. It holds entities, value objects, enums, domain exceptions and domain rules. It references nothing else.
- **Application** references only Domain. It holds commands, queries, their handlers, validators, DTOs, and the interfaces (ports) that the outer layers must implement, such as repositories and external services. It contains no Entity Framework types and no HTTP types.
- **Infrastructure** references Application and Domain. It holds the Entity Framework `DbContext`, entity configurations, migrations, repository implementations and every other implementation of an Application interface.
- **Api** references Application and Infrastructure. It is the composition root: it registers dependencies, configures the HTTP pipeline, and defines thin endpoints. It contains no business logic.

Rules that follow from this:

- Business rules live in Domain entities and value objects, not in handlers, not in endpoints, and not in the database layer.
- Application depends on abstractions it owns. Infrastructure supplies the implementations.
- Dependency injection is constructor injection only. No service locator, no static access to services.
- Data crosses layer boundaries as DTOs or domain types. Entity Framework entities are never returned from an endpoint.

## CQRS and the command handler pattern

- A **command** is an immutable request to change state. It is named as an imperative verb phrase, such as `CreateWidgetCommand`.
- A **query** is an immutable request to read state. It is named for what it returns, such as `GetWidgetByIdQuery`. A query never changes state.
- Each command and each query has exactly one **handler**, a class that does exactly that one thing. Handlers are named after what they handle, such as `CreateWidgetCommandHandler`, and implement a generic handler interface, such as `ICommandHandler<TCommand, TResult>` or `IQueryHandler<TQuery, TResult>`.
- A command handler loads the aggregate, calls domain behavior, saves, and returns only an identifier or a result type. It does not return the entity.
- A query handler returns a DTO shaped for the caller. It reads with `AsNoTracking`, and it projects to the DTO in the query instead of loading whole entities.
- An endpoint does three things only: map the request into a command or query, call the handler, map the result into a response. An endpoint depends on the handler interface it needs.
- Validation of a command or query happens before its handler runs, in a validator class of its own.
- A handler does not call another handler. Shared behavior goes into a domain method or a named collaborator.

## Entity Framework

- The `DbContext` and everything that touches it live in Infrastructure.
- Each entity has its own `IEntityTypeConfiguration<T>` class in its own file. Do not configure entities with attributes on domain types and do not configure them inline in `OnModelCreating`.
- Every data access method is asynchronous, ends in `Async`, and accepts a `CancellationToken`.
- Schema changes are made only through migrations.
- Queries that do not modify data use `AsNoTracking`.
- A repository exposes domain-level operations, not `IQueryable`.

## Clean Code rules

**Names**
- A name states intent. A reader should not need to read the body to learn what something is or does.
- No abbreviations, no single-letter names except a loop index in a very short scope, no encodings, no type prefixes other than `I` on interfaces.
- Classes and types are nouns. Methods are verbs. Booleans read as questions: `IsActive`, `HasExpired`, `CanApprove`.
- One word per concept across the code base. Do not use `Fetch`, `Get` and `Retrieve` for the same idea.
- Use names from the solution domain and the problem domain, never meaningless distinctions such as `Data`, `Info`, `Manager`, `Helper` or `Processor`.
- A name's length matches its scope: short in a small scope, descriptive across a wide one.

**Functions and methods**
- A method does one thing, at one level of abstraction, and does it well.
- Methods are small. Extract until each one reads as a short sequence of named steps.
- Zero to two parameters is ideal and three is the limit. Group more into a parameter object.
- No boolean flag parameters. Split into two methods.
- No hidden side effects. A method named as a query does not change state.
- A method either does something or answers something, never both.
- Prefer guard clauses to nesting. Return early.
- Never return `null` and never pass `null`. Use an empty collection, a result type, or an explicit exception.
- Prefer exceptions to error codes. Throw specific exception types, each in its own file.
- Do not repeat yourself. Duplicated logic becomes one named method.

**Classes**
- A class has a single reason to change, and it is small.
- Classes are cohesive: the methods use the fields. If they do not, split the class.
- Depend on abstractions, not concretions. Open for extension, closed for modification.
- Hide internals. Fields are private, classes are `sealed` unless built for inheritance, and members default to the narrowest access.
- Follow the Law of Demeter: a method talks to its own members, its parameters, and objects it creates, not to the internals of what they return.
- Prefer composition over inheritance.
- Keep data and the behavior that uses it together. Avoid anemic domain types.

**Formatting and structure**
- Code reads top to bottom like a newspaper: the high-level idea first, details below.
- Related code stays close together. Declare variables near their first use.
- Keep lines short enough to read without scrolling.
- Leave the code better than you found it. Small improvements are part of every change.

**Tests**
- Tests are clean code too. They are Fast, Independent, Repeatable, Self-validating and Timely.
- One concept per test. Name each test for the behavior it checks, in the form `Method_Scenario_ExpectedResult`.
- Tests arrange, act and assert in that order with no logic of their own.

## Code Complete rules

**Complexity and design**
- Managing complexity is the primary technical goal. Choose the design that makes the next reader's job easiest.
- Hide design decisions behind abstractions and keep each routine's interface small and consistent.
- Aim for high cohesion and loose coupling. A routine and a class each have one clear purpose.
- Build in layers of abstraction, and keep each layer's vocabulary consistent.

**Routines**
- Give each routine a single purpose and a name that describes everything it does.
- Keep routines short enough to hold in your head, with nesting no deeper than three levels.
- Order parameters consistently. Use every parameter that is declared.
- Limit the use of `out` and `ref` parameters.

**Variables and data**
- Declare each variable on its own line, as late as possible, initialized where it is declared.
- Keep a variable's scope and live time as small as possible.
- Each variable has one purpose. Never reuse a variable for two meanings.
- Name for the meaning, not the value. A name never says `temp`, `value`, `data` or `result` on its own.
- No magic numbers or magic strings. Give each a named constant or an enum member.
- Use types to carry meaning. Use an enum instead of a set of integers or strings, and a value object instead of a bare primitive when the value has rules.
- Prefer positive conditions and extract complex conditions into named booleans or methods.

**Conditionals and loops**
- Write the normal path first and the unusual path after it. Put the common case first in `if` and `switch`.
- Always use braces, even for one statement.
- Replace long chains of `if` with a switch expression or a lookup table when the logic is a mapping.
- Keep loop bodies short, give loop variables meaningful names, and do not modify the loop index inside the body.

**Defensive programming**
- Validate all input at the boundary where it enters the system, and trust validated data inside it.
- Fail fast and loudly on a broken precondition, with an exception that names what was violated.
- Assertions are for impossible conditions, and exceptions are for conditions that can happen.
- Handle errors at the level that can do something about them. Never swallow an exception.

**Construction process**
- Design the routine before writing it, then write it, then review it. Do not code before the purpose and the interface are clear.
- Do not optimize before measuring. Make it correct and clear first.
- Refactor in small steps, and re-run the tests after each step.

## C# conventions

- Namespaces match the folder structure and use the file-scoped form.
- Nullable reference types and implicit usings are enabled.
- PascalCase for types, methods, properties, events, constants and enum members. camelCase for parameters and locals. `_camelCase` for private fields. `I` prefix for interfaces, and no other prefixes or suffixes that repeat the type.
- Asynchronous methods return `Task` or `Task<T>`, end in `Async`, and pass the `CancellationToken` through to every call that accepts one.
- Use `var` only when the type is obvious from the right-hand side.
- Prefer `record` for immutable messages such as commands, queries and DTOs, each in its own file.
- Prefer immutable data. Properties are `init` or have private setters unless there is a reason otherwise.
- Prefer `IReadOnlyList<T>` and `IReadOnlyCollection<T>` over mutable collections in signatures.
- Use `sealed` on classes by default.
- Use `nameof` instead of string literals for member names.
- Order members consistently: constants, fields, constructors, properties, public methods, private methods.