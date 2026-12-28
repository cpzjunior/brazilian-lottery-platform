| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) |
|---|---|

# Brazilian Lottery Platform

A .NET 10 application for managing Brazilian lottery data, generating games, and providing features through REST APIs and the Model Context Protocol (MCP).

The platform does not place bets, purchase tickets, or participate in lottery draws. Its purpose is to provide historical data, calculate ticket distributions based on budgets, and generate numerical combinations.

Game generation does not increase the statistical probability of a combination being drawn. In a fair draw, every combination has the same probability, and draws are independent events: previous results do not influence future results.

## Data Source

The draw history is retrieved through the public API provided by [LotoGestão](https://lotogestao.com.br/api/), which provides Brazilian lottery data.

Using this API eliminates the need to manually maintain an independent database of up-to-date results. The application imports data from LotoGestão and stores it locally for subsequent use.

The external provider is queried in two situations:

- **Explicit import:** when the import endpoint is called.
- **On-demand import:** upon the first game generation request for a lottery configuration whose history contains no records.

After import, the historical data is available locally. Subsequent requests use the stored data without querying the external provider again as long as historical records are available.

Credit to [LotoGestão](https://lotogestao.com.br/api/) for making the API and data used by this platform publicly available.

## Data Persistence

The application supports two storage options, configurable through `appsettings.json`:

- **InMemory:** uses an in-memory database, suitable for development, testing, and execution without data persistence.
- **SQLite:** uses a `.db` file to persist lottery configurations and draw histories across executions.

The default provider is SQLite. The configuration can be changed according to the execution environment.

Configuration example:

```json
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

#### `GET /health`

Returns the application's health status and the current UTC timestamp.

- **Request:** no parameters and no body.
- **Response `200 OK`:**

```json
{
  "status": "Healthy",
  "timestamp": "2026-11-30T15:49:58Z"
}
```

### Lottery Configuration

#### `GET /api/lottery/config`

Retrieves all lottery configurations.

- **Request:** no parameters and no body.
- **Response `200 OK`:** list of `LotteryConfig` objects. An object contains `id`, `name`, number and value limits, `basePrice`, game limits, and scoring parameters.

```json
[
  {
    "id": "MegaSena",
    "name": "Mega-Sena",
    "minNumbersPerGame": 6,
    "maxNumbersPerGame": 20,
    "minValue": 1,
    "maxValue": 60,
    "basePrice": 6,
    "minBins": 3,
    "maxBins": 6,
    "minParity": 2,
    "maxParity": 4,
    "minRepetition": 0,
    "maxRepetition": 6,
    "minSum": 100,
    "maxSum": 300,
    "recentHalfLife": 100,
    "lambda": 0.5,
    "alpha": 1.0,
    "beta": 1.0,
    "gamma": 1.0,
    "gapEpsilon": 1.2,
    "delta": 1.0
  }
]
```

#### `GET /api/lottery/config/{id}`

Retrieves a configuration by its identifier.

- **Request:** `id` in the path.
- **Response `200 OK`:** `LotteryConfig` object.
- **Error `404 Not Found`:** the configuration does not exist.

#### `POST /api/lottery/config`

Creates a lottery configuration.

- **Request:** `LotteryConfig` object in the body.
- **Response `201 Created`:** returns the created configuration in the body.
- **Error `409 Conflict`:** a configuration with the same `id` already exists.

#### `PUT /api/lottery/config`

Updates an existing configuration.

- **Request:** complete `LotteryConfig` object in the body.
- **Response `204 No Content`:** update completed.
- **Errors:** `400 Bad Request` for invalid data and `404 Not Found` when the configuration does not exist.

#### `DELETE /api/lottery/config/{id}`

Deletes a configuration by its identifier.

- **Request:** `id` in the path.
- **Response `204 No Content`:** deletion completed.
- **Error `404 Not Found`:** the configuration does not exist.

### Lottery History

All history operations are linked to the lottery configuration identifier (`lotteryConfigId`).

#### `GET /api/lottery/history/{lotteryConfigId}`

Retrieves the entire draw history for the configuration.

- **Request:** `lotteryConfigId` in the path and no body.
- **Response `200 OK`:** list of `LotteryHistory` objects.

```json
[
  {
    "lotteryConfigId": "MegaSena",
    "draw": 2690,
    "numbers": [1, 2, 3, 4, 5, 6]
  }
]
```

- **Error `404 Not Found`:** the configuration does not exist.

#### `GET /api/lottery/history/{lotteryConfigId}/{draw}`

Retrieves a specific draw.

- **Request:** `lotteryConfigId` and `draw` in the path.
- **Response `200 OK`:** `LotteryHistory` object containing `lotteryConfigId`, `draw`, and `numbers`.
- **Error `404 Not Found`:** the configuration or draw does not exist.

#### `GET /api/lottery/history/{lotteryConfigId}/latest`

Retrieves the most recent draw.

- **Request:** `lotteryConfigId` in the path.
- **Response `200 OK`:** `LotteryHistory` object.
- **Error `404 Not Found`:** no history is available or the configuration does not exist.

#### `POST /api/lottery/history`

Adds a draw record.

- **Request:** complete `LotteryHistory` object in the body, including `lotteryConfigId`.

```json
{
  "lotteryConfigId": "MegaSena",
  "draw": 2690,
  "numbers": [1, 2, 3, 4, 5, 6]
}
```

- **Response `201 Created`:** returns the created draw.
- **Errors:** `404 Not Found` for a non-existent configuration and `409 Conflict` when the draw already exists.

#### `PUT /api/lottery/history`

Updates an existing draw record.

- **Request:** complete `LotteryHistory` object in the body, including `lotteryConfigId`.

```json
{
  "lotteryConfigId": "MegaSena",
  "draw": 2690,
  "numbers": [1, 2, 3, 4, 5, 6]
}
```

- **Response `204 No Content`:** update completed.
- **Errors:** `404 Not Found` when the configuration or draw does not exist.

#### `DELETE /api/lottery/history/{lotteryConfigId}/{draw}`

Deletes a specific draw.

- **Request:** `lotteryConfigId` and `draw` in the path.
- **Response `204 No Content`:** deletion completed.
- **Error `404 Not Found`:** the draw does not exist.

#### `POST /api/lottery/history/{lotteryConfigId}/import`

Imports and replaces the entire configuration history using the external provider.

- **Request:** `lotteryConfigId` in the path and no body.
- **Response `204 No Content`:** local history replaced by the imported data.
- **Error `404 Not Found`:** the configuration does not exist.

### Games

The game endpoints handle combination generation and ticket distribution calculations based on a budget.

#### `POST /api/lottery/game/generate/{lotteryConfigId}`

Generates games based on groups defined by number count and quantity. If the history is empty, performs the initial import before generation.

- **Request:** list of objects in the body, containing `numbers`, `quantity`, and optionally `fixedNumbers` and `fixedNumbersInAllGames`; `lotteryConfigId` in the path. By default, fixed numbers are included in at least one game in each group. Set `fixedNumbersInAllGames` to `true` to include them in every game. Numbers outside the lottery's range are ignored.

```json
[
  {
    "numbers": 6,
    "quantity": 3,
    "fixedNumbers": [7, 23],
    "fixedNumbersInAllGames": false
  },
  {
    "numbers": 7,
    "quantity": 2
  }
]
```

Groups with a quantity less than or equal to zero or a number of selections outside the configuration limits are ignored.

The numbers shared by any two games of the same response, including games of different groups, are limited. The limit is `maxRepetition / minNumbersPerGame` times the size of the smaller game, rounded, and never below the overlap that the lottery range makes unavoidable. For example, with `maxRepetition` 1 and `minNumbersPerGame` 6, games of 12 and 11 numbers share at most 2. Fixed numbers do not count. When no more games fit, the limit is raised one number at a time. The same rule applies to generation by budget.

- **Response `200 OK`:** list of `LotteryGameResponse` objects.

```json
[
  {
    "numbers": [4, 12, 23, 31, 45, 58]
  }
]
```

- **Errors:** `404 Not Found` for a non-existent configuration and `422 Unprocessable Content` when a valid combination cannot be generated.

#### `POST /api/lottery/game/budget/distribution/{lotteryConfigId}`

Calculates ticket distribution for a budget while minimizing the number of physical tickets. Does not generate numbers.

- **Request:** simple decimal number in the body, for example `500`; `lotteryConfigId` in the path.
- **Response `200 OK`:**

```json
{
  "budget": 500,
  "totalCost": 465,
  "remainingBudget": 35,
  "totalTickets": 75,
  "distribution": [
    {
      "numbers": 6,
      "unitPrice": 5,
      "quantity": 72,
      "subtotal": 360
    }
  ]
}
```

- **Errors:** `404 Not Found` for a non-existent configuration and `422 Unprocessable Content` for an insufficient or invalid budget.

#### `POST /api/lottery/game/budget/generate/{lotteryConfigId}`

Calculates the distribution and generates the corresponding games.

- **Request:** object containing the budget and optionally `fixedNumbers` and `fixedNumbersInAllGames` in the body; `lotteryConfigId` in the path. Fixed numbers are included in at least one game by default, or in every game when `fixedNumbersInAllGames` is `true`. Numbers outside the lottery's range are ignored.

```json
{
  "budget": 500,
  "fixedNumbers": [7, 23],
  "fixedNumbersInAllGames": false
}
```

- **Response `200 OK`:**

```json
{
  "distribution": {
    "budget": 500,
    "totalCost": 465,
    "remainingBudget": 35,
    "totalTickets": 75,
    "distribution": []
  },
  "games": [
    {
      "numbers": [4, 12, 23, 31, 45, 58]
    }
  ]
}
```

- **Errors:** `404 Not Found` for a non-existent configuration and `422 Unprocessable Content` for an insufficient or invalid budget.

### Configuration Optimization

The optimization endpoint iteratively adjusts the parameters of a lottery configuration based on draw history, using temporal validation to evaluate the results: each draw is predicted only from the draws before it.

The most recent `validationDraws` draws are held out of the tuning. Parameters are tuned on the older draws, and the optimized configuration is kept only if it also does better than the starting one on the held-out draws, which it never saw. Otherwise the starting configuration is restored. A gain only on the tuning draws is most likely fitted noise.

Optimization starts with the values currently stored in the configuration and persists the results at the end of each iteration, allowing an interrupted execution to resume from the last saved parameters.

The local frequency weighs every draw, with weights that halve every `recentHalfLife` draws back in time, so no fixed window has to be chosen and the weights adapt gradually if the draw pattern changes.

#### `POST /api/lottery/optimization/{lotteryConfigId}`

- **Request:** `lotteryConfigId` in the path and the object below in the body.

```json
{
  "maxIterations": 20,
  "minimumImprovement": 0.01,
  "gamesPerDraw": 1,
  "randomSeed": 12345,
  "validationDraws": 300
}
```

All fields have default values on the server and can be omitted. `validationDraws` set to `0` disables the validation and tunes on every draw.

- **Response `200 OK`:** the stored configuration and the scores, in average hits per generated game, of the starting and optimized parameters:

```json
{
  "config": { "id": "mega-sena", "recentHalfLife": 300, "lambda": 0.55, "...": "..." },
  "accepted": true,
  "tuningDraws": 2790,
  "validationDraws": 300,
  "startingTuningScore": 0.612,
  "optimizedTuningScore": 0.641,
  "startingValidationScore": 0.598,
  "optimizedValidationScore": 0.607
}
```
- **Errors:** `404 Not Found` for a non-existent configuration, `422 Unprocessable Content` for insufficient history (at least two draws must remain for tuning), and `500` for internal failures.

Optimization is experimental and does not represent a prediction of future results or guarantee an increased probability of winning. In fair draws, all combinations have the same probability.

#### Structured Error Format

The application's error responses use the following object:

```json
{
  "code": "NotFound",
  "type": 404,
  "message": "Resource not found."
}
```

## Model Context Protocol (MCP)

The MCP server provides lottery features through the `/mcp` endpoint for MCP-compatible clients.

The MCP server and REST API share the same application and domain logic, avoiding duplication of business rules.

## Running the Application

Run the application from the repository root:

```bash
dotnet run --project src/BrazilianLotteryPlatform
```

The application uses the HTTPS profile configured in the project.

## Running the Tests

Run the tests from the repository root:

```bash
dotnet test
```

## Contributing

Contributions are welcome!

To contribute to this project:

1. Fork the repository.
2. Create a branch for your changes.
3. Implement your changes and ensure that the project builds correctly.
4. Run the existing tests and add new tests when applicable.
5. Submit a Pull Request describing your changes.

To report bugs, request features, or ask questions, open an issue.

By contributing, you agree that your contributions will be licensed under the same license as this project.

## License

This project is licensed under the MIT License.
