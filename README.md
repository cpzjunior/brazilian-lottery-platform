🇺🇸 [English](README.md) | 🇧🇷 [Português](README.pt-BR.md)

# Brazilian Lottery Platform

A .NET 10 application for managing Brazilian lottery data, generating games, and providing access through REST APIs and the Model Context Protocol (MCP).

The platform does not place bets, purchase tickets, or participate in lottery draws. Its purpose is to provide data, calculate game distributions based on budgets, and generate number combinations.

Generating games does not increase the statistical probability of a combination being drawn. In a fair lottery draw, every combination has the same probability, and draws are independent events: previous results do not influence future results.

## REST API Endpoints

### Health

| Method | Endpoint | Description |
|---|---|---|
| GET | `/health` | Returns the application's health status and the current UTC timestamp. |

### Lottery Configuration

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/lottery/config` | Retrieves all lottery configurations. |
| GET | `/api/lottery/config/{id}` | Retrieves a lottery configuration by its identifier. |
| POST | `/api/lottery/config` | Creates a lottery configuration. |
| PUT | `/api/lottery/config/{id}` | Updates a lottery configuration. |
| DELETE | `/api/lottery/config/{id}` | Deletes a lottery configuration. |

### Lottery History

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/lottery/history/{lotteryType}` | Retrieves the complete draw history. |
| GET | `/api/lottery/history/{lotteryType}/{drawId}` | Retrieves a specific draw. |
| GET | `/api/lottery/history/latest/{lotteryType}` | Retrieves the latest draw. |
| POST | `/api/lottery/history/{lotteryType}` | Adds or updates draw results. |
| POST | `/api/lottery/history/import/{lotteryType}` | Imports draw history from a CSV file. |

### Game Generation

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/lottery/game/generate/{lotteryType}` | Generates games based on user-defined criteria. |

### Budget-Based Game Distribution

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/lottery/game/budget/distribution/{lotteryType}` | Calculates the quantities and ticket sizes for a given budget, minimizing the number of physical tickets. Does not generate numbers. |
| POST | `/api/lottery/game/budget/generate/{lotteryType}` | Calculates the ticket distribution and generates the corresponding games. |

## Model Context Protocol (MCP)

The MCP server provides lottery functionality through the `/mcp` endpoint for MCP-compatible clients.

The MCP server and the REST API share the same application and domain logic.

## Running the Application

Run the application from the repository root:

```bash
dotnet run --project src/BrazilianLotteryPlatform
```

The application uses the HTTPS profile configured in the project.

## Running Tests

Run the tests from the repository root:

```bash
dotnet test
```

## Contributing

Contributions are welcome!

To contribute to this project:

1. Fork the repository.
2. Create a branch for your changes.
3. Make your changes and ensure the project builds successfully.
4. Run the existing tests and add new tests when applicable.
5. Submit a Pull Request describing your changes.

For bug reports, feature requests, or questions, please open an issue.

By contributing, you agree that your contributions will be licensed under the same license as this project.

## License

This project is licensed under the MIT License.