# Decision notes

**Minimal API instead of controllers for everything.** For an API this size, controllers are mostly ceremony. Minimal API keeps each endpoint close to its setup and the code stays easy to read. If this ever grew to dozens of routes, I'd reconsider.

**Layers even in a small project.** This could all live in `Program.cs`, but then the example wouldn't show anything. Splitting Domain, Application, and Infrastructure is what lets me swap the in-memory repository for SQL Server later without rewriting any business rules.

**Index for the query, not for the table.** The schema indexes by customer and date because that's how orders actually get looked up. Adding an index to every column "just in case" only makes writes heavier.

**Tests on the service, not the endpoint.** The rule for creating an order lives in `OrderService`, so that's where I test it. It's fast, and it doesn't need the whole API running.
