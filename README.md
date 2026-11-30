🇺🇸 [English](README.md) | 🇧🇷 [Português](README.pt-BR.md)

# Brazilian Lottery Platform

A .NET 10 application for managing Brazilian lottery data, generating games, and providing features through REST APIs and the Model Context Protocol (MCP).

The platform does not place bets, purchase tickets, or participate in lottery draws. Its purpose is to provide historical data, calculate game distributions based on budgets, and generate number combinations.

Game generation does not increase the statistical probability of a combination being drawn. In a fair draw, every combination has the same probability, and draws are independent events: previous results do not influence future results.

## Data Source

Lottery draw history is obtained through the public [LotoGestão API](https://lotogestao.com.br/api/), which provides data for Brazilian lotteries.

Using this API eliminates the need to manually maintain a separate database of updated results. The application imports data from LotoGestão and stores it locally for subsequent use.

The external provider is queried in two situations:

- **Explicit import:** when the import endpoint is called.
- **On-demand import:** when a game generation request is made for a lottery configuration whose history contains no records.

After import, the history is available locally. Subsequent requests use the stored data without querying the external provider again while history records are available.

Credit to [LotoGestão](https://lotogestao.com.br/api/) for making the public API and data used by this platform available.

## Data Persistence

The application supports two storage options, configurable through `appsettings.json`:

- **InMemory:** uses an in-memory database, suitable for development, testing, and running without data persistence.
- **SQLite:** uses a `.db` file to persist lottery configurations and draw history between executions.

SQLite is the default provider. The configuration can be changed according to the execution environment.

Configuration example:

```json id="fginry"
{
  "Database": {
    "Provider": "SQLite"
  },
  "ConnectionStrings": {
    "BrazilianLotteryPlatform": "Data Source=Infrastructure/Data/brazilian-lottery.db"
  }
}
```

## REST API Endpoints

### Health

| Method | Endpoint | Description |
|---|---|---|
| GET | `/health` | Returns the application's health status and the current UTC timestamp. |

### Lottery Configuration

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/lottery/config` | Retrieves all lottery configurations. |
| GET | `/api/lottery/config/{id}` | Retrieves a lottery configuration by identifier. |
| POST | `/api/lottery/config` | Creates a lottery configuration. |
| PUT | `/api/lottery/config` | Updates a lottery configuration. |
| DELETE | `/api/lottery/config/{id}` | Deletes a lottery configuration. |

### Lottery History

All history operations are associated with the lottery configuration identifier (`lotteryConfigId`).

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/lottery/history/{lotteryConfigId}` | Retrieves the entire draw history for the configuration. |
| GET | `/api/lottery/history/{lotteryConfigId}/{draw}` | Retrieves a specific draw. |
| GET | `/api/lottery/history/{lotteryConfigId}/latest` | Retrieves the latest draw. |
| POST | `/api/lottery/history/{lotteryConfigId}` | Adds a draw record. |
| PUT | `/api/lottery/history/{lotteryConfigId}` | Updates a draw record. |
| DELETE | `/api/lottery/history/{lotteryConfigId}/{draw}` | Deletes a specific draw. |
| POST | `/api/lottery/history/{lotteryConfigId}/import` | Imports and replaces the entire configuration history using the external provider. |

### Games

The game endpoints cover combination generation and ticket distribution calculations based on a budget.

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/lottery/game/generate/{lotteryConfigId}` | Generates games based on user-defined criteria. If the configuration history is empty, performs the initial import before generation. |
| POST | `/api/lottery/game/budget/distribution/{lotteryConfigId}` | Calculates the quantities and ticket sizes for a given budget, minimizing the number of physical tickets. Does not generate numbers. |
| POST | `/api/lottery/game/budget/generate/{lotteryConfigId}` | Calculates ticket distribution and generates the corresponding games. |

### Configuration Optimization

The optimization endpoint iteratively adjusts the parameters of a lottery configuration based on historical draw data, using temporal validation to evaluate the results.

The optimization starts with the values currently stored in the configuration and persists the results at the end of each iteration, allowing an interrupted execution to resume from the last saved parameters.

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/lottery/optimization/{lotteryConfigId}` | Optimizes the lottery configuration parameters based on historical draw data. |

The request body allows you to configure the execution limits and convergence criteria:

```json id="44k78x"
{
  "maxIterations": 20,
  "minimumImprovement": 0.0001,
  "convergenceTolerance": 0.001,
  "integerConvergenceTolerance": 1,
  "gamesPerDraw": 1,
  "randomSeed": 12345
}
```

Optimization is experimental and does not represent a prediction of future results or guarantee an increased probability of winning. In fair draws, all combinations have the same probability.

## Model Context Protocol (MCP)

The MCP server provides lottery features through the `/mcp` endpoint for MCP-compatible clients.

The MCP server and REST API share the same application and domain logic, avoiding duplication of business rules.

## Running the Application

Run the application from the repository root:

```bash id="3itwov"
dotnet run --project src/BrazilianLotteryPlatform
```

The application uses the HTTPS profile configured in the project.

## Running Tests

Run the tests from the repository root:

```bash id="hqcxgh"
dotnet test
```

## Contributing

Contributions are welcome!

To contribute to this project:

1. Fork the repository.
2. Create a branch for your changes.
3. Implement your changes and ensure that the project builds successfully.
4. Run the existing tests and add new tests where applicable.
5. Submit a Pull Request describing your changes.

To report bugs, request features, or ask questions, open an issue.

By contributing, you agree that your contributions will be licensed under the same license as this project.

## License

This project is licensed under the MIT License.