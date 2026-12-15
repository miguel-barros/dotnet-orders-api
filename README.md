# Orders API in .NET

A small project to show how I structure a C#/.NET API around something as ordinary as orders: a Minimal API at the edge, the business rules kept separate, and the database thought through before it becomes a problem. The data is made up and the repository lives in memory. The point here is the structure, not pretending this is a finished system.

The layout is the classic layered split, without going overboard. `Domain` holds the entity and its rules, `Application` holds the use case (creating and listing orders), and `Infrastructure` holds the repository. For now that repository just keeps everything in a list; swapping it for a real SQL Server implementation shouldn't require touching the other layers. There's a sample schema in `db/schema.sql`, with an index built around the query this kind of system runs most: one customer's orders, newest first.

Swagger is wired up so you can poke at the endpoints without reaching for another tool.

## Running it

You'll need the .NET 8 SDK or newer:

```bash
dotnet run --project src/Orders.Api
dotnet test tests/Orders.Tests
```

Once the API is up, Swagger is at `/swagger` on whatever port the environment picks.

## What's missing before this could be taken seriously

- A real repository backed by SQL Server (the interface is already there for the swap)
- Proper input validation and a consistent error response shape
- Authentication. Right now anyone can create an order, which is only fine because this is a demo

The reasoning behind a few of these choices is in [docs/decisions.md](docs/decisions.md).
