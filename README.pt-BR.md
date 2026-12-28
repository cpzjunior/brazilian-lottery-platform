| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) |
|---|---|

# Plataforma de Loterias Brasileiras

Uma aplicação .NET 10 para gerenciar dados de loterias brasileiras, gerar jogos e disponibilizar funcionalidades por meio de APIs REST e do Model Context Protocol (MCP).

A plataforma não realiza apostas, não compra bilhetes e não participa de concursos. Seu propósito é disponibilizar dados históricos, calcular distribuições de jogos com base em orçamentos e gerar combinações numéricas.

A geração de jogos não aumenta a probabilidade estatística de uma combinação ser sorteada. Em um sorteio justo, cada combinação possui a mesma probabilidade, e os concursos são eventos independentes: resultados anteriores não influenciam resultados futuros.

## Fonte de Dados

O histórico de sorteios é obtido por meio da API pública do [LotoGestão](https://lotogestao.com.br/api/), que disponibiliza dados das loterias brasileiras.

O uso dessa API evita a necessidade de manter manualmente uma base própria de resultados atualizados. A aplicação importa os dados do LotoGestão e os armazena localmente para utilização posterior.

A consulta ao provedor externo ocorre em duas situações:

- **Importação explícita:** quando o endpoint de importação é chamado.
- **Importação sob demanda:** na primeira solicitação de geração de jogos para uma configuração de loteria cujo histórico ainda não possui registros.

Após a importação, o histórico fica disponível localmente. As chamadas seguintes utilizam os dados armazenados, sem consultar novamente o provedor externo enquanto houver histórico disponível.

Créditos ao [LotoGestão](https://lotogestao.com.br/api/) pela disponibilização pública da API e dos dados utilizados pela plataforma.

## Persistência de Dados

A aplicação suporta duas opções de armazenamento, configuráveis por meio do `appsettings.json`:

- **InMemory:** utiliza um banco de dados em memória, adequado para desenvolvimento, testes e execução sem persistência dos dados.
- **SQLite:** utiliza um arquivo `.db` para persistir as configurações de loteria e os históricos de sorteios entre execuções.

O provedor padrão é o SQLite. A configuração pode ser alterada conforme o ambiente de execução.

Exemplo de configuração:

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

## Endpoints da API REST

### Health

#### `GET /health`

Retorna o status de saúde da aplicação e o timestamp atual em UTC.

- **Request:** sem parâmetros e sem corpo.
- **Response `200 OK`:**

```json
{
  "status": "Healthy",
  "timestamp": "2026-11-30T15:49:58Z"
}
```

### Configuração de Loteria

#### `GET /api/lottery/config`

Recupera todas as configurações de loteria.

- **Request:** sem parâmetros e sem corpo.
- **Response `200 OK`:** lista de objetos `LotteryConfig`. Um objeto contém `id`, `name`, limites de números e valores, `basePrice`, limites de jogos e parâmetros de pontuação.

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

Recupera uma configuração pelo identificador.

- **Request:** `id` no path.
- **Response `200 OK`:** objeto `LotteryConfig`.
- **Erro `404 Not Found`:** a configuração não existe.

#### `POST /api/lottery/config`

Cria uma configuração de loteria.

- **Request:** objeto `LotteryConfig` no corpo.
- **Response `201 Created`:** retorna a configuração criada no corpo.
- **Erro `409 Conflict`:** já existe uma configuração com o mesmo `id`.

#### `PUT /api/lottery/config`

Atualiza uma configuração existente.

- **Request:** objeto `LotteryConfig` completo no corpo.
- **Response `204 No Content`:** atualização concluída.
- **Erros:** `400 Bad Request` para dados inválidos e `404 Not Found` quando a configuração não existe.

#### `DELETE /api/lottery/config/{id}`

Exclui uma configuração pelo identificador.

- **Request:** `id` no path.
- **Response `204 No Content`:** exclusão concluída.
- **Erro `404 Not Found`:** a configuração não existe.

### Histórico de Loterias

Todas as operações de histórico são vinculadas ao identificador da configuração de loteria (`lotteryConfigId`).

#### `GET /api/lottery/history/{lotteryConfigId}`

Recupera todo o histórico de sorteios da configuração.

- **Request:** `lotteryConfigId` no path e sem corpo.
- **Response `200 OK`:** lista de objetos `LotteryHistory`.

```json
[
  {
    "lotteryConfigId": "MegaSena",
    "draw": 2690,
    "numbers": [1, 2, 3, 4, 5, 6]
  }
]
```

- **Erro `404 Not Found`:** a configuração não existe.

#### `GET /api/lottery/history/{lotteryConfigId}/{draw}`

Recupera um sorteio específico.

- **Request:** `lotteryConfigId` e `draw` no path.
- **Response `200 OK`:** objeto `LotteryHistory` com `lotteryConfigId`, `draw` e `numbers`.
- **Erro `404 Not Found`:** a configuração ou o sorteio não existe.

#### `GET /api/lottery/history/{lotteryConfigId}/latest`

Recupera o sorteio mais recente.

- **Request:** `lotteryConfigId` no path.
- **Response `200 OK`:** objeto `LotteryHistory`.
- **Erro `404 Not Found`:** não há histórico ou a configuração não existe.

#### `POST /api/lottery/history`

Adiciona um registro de sorteio.

- **Request:** objeto `LotteryHistory` completo no corpo, incluindo `lotteryConfigId`.

```json
{
  "lotteryConfigId": "MegaSena",
  "draw": 2690,
  "numbers": [1, 2, 3, 4, 5, 6]
}
```

- **Response `201 Created`:** retorna o sorteio criado.
- **Erros:** `404 Not Found` para configuração inexistente e `409 Conflict` para sorteio já existente.

#### `PUT /api/lottery/history`

Atualiza um registro de sorteio existente.

- **Request:** objeto `LotteryHistory` completo no corpo, incluindo `lotteryConfigId`.

```json
{
  "lotteryConfigId": "MegaSena",
  "draw": 2690,
  "numbers": [1, 2, 3, 4, 5, 6]
}
```

- **Response `204 No Content`:** atualização concluída.
- **Erros:** `404 Not Found` quando a configuração ou o sorteio não existe.

#### `DELETE /api/lottery/history/{lotteryConfigId}/{draw}`

Exclui um sorteio específico.

- **Request:** `lotteryConfigId` e `draw` no path.
- **Response `204 No Content`:** exclusão concluída.
- **Erro `404 Not Found`:** o sorteio não existe.

#### `POST /api/lottery/history/{lotteryConfigId}/import`

Importa e substitui todo o histórico da configuração utilizando o provedor externo.

- **Request:** `lotteryConfigId` no path e sem corpo.
- **Response `204 No Content`:** histórico local substituído pela importação.
- **Erro `404 Not Found`:** a configuração não existe.

### Jogos

Os endpoints de jogos concentram a geração de combinações e o cálculo da distribuição de bilhetes com base em um orçamento.

#### `POST /api/lottery/game/generate/{lotteryConfigId}`

Gera jogos com base em grupos de quantidade e tamanho. Se o histórico estiver vazio, realiza a importação inicial antes da geração.

- **Request:** lista de objetos no corpo, com `numbers`, `quantity`, `fixedNumbers` (opcional) e `fixedNumbersInAllGames` (opcional); `lotteryConfigId` no path. Por padrão, as dezenas fixas devem aparecer em pelo menos um jogo de cada grupo. Defina `fixedNumbersInAllGames` como `true` para incluí-las em todos os jogos. Dezenas fora do intervalo da loteria são ignoradas.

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

Grupos com quantidade menor ou igual a zero ou número de escolhas fora dos limites da configuração são ignorados.

As dezenas em comum entre dois jogos quaisquer da mesma resposta, inclusive de grupos diferentes, são limitadas. O limite é `maxRepetition / minNumbersPerGame` vezes o tamanho do menor jogo, arredondado, e nunca fica abaixo da repetição que o intervalo da loteria torna inevitável. Por exemplo, com `maxRepetition` 1 e `minNumbersPerGame` 6, jogos de 12 e 11 dezenas têm no máximo 2 em comum. Dezenas fixas não contam. Quando não cabem mais jogos, o limite sobe uma dezena por vez. A mesma regra vale para a geração por orçamento.

- **Response `200 OK`:** lista de objetos `LotteryGameResponse`.

```json
[
  {
    "numbers": [4, 12, 23, 31, 45, 58]
  }
]
```

- **Erros:** `404 Not Found` para configuração inexistente e `422 Unprocessable Content` quando não é possível gerar uma combinação válida.

#### `POST /api/lottery/game/budget/distribution/{lotteryConfigId}`

Calcula a distribuição de bilhetes para um orçamento, minimizando o número de bilhetes físicos. Não gera números.

- **Request:** número decimal simples no corpo, por exemplo `500`; `lotteryConfigId` no path.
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

- **Erros:** `404 Not Found` para configuração inexistente e `422 Unprocessable Content` para orçamento insuficiente ou inválido.

#### `POST /api/lottery/game/budget/generate/{lotteryConfigId}`

Calcula a distribuição e gera os jogos correspondentes.

- **Request:** objeto no corpo com o orçamento e, opcionalmente, `fixedNumbers` e `fixedNumbersInAllGames`; `lotteryConfigId` no path. As dezenas fixas são incluídas em pelo menos um jogo por padrão ou em todos quando `fixedNumbersInAllGames` for `true`. Dezenas fora do intervalo da loteria são ignoradas.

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

- **Erros:** `404 Not Found` para configuração inexistente e `422 Unprocessable Content` para orçamento insuficiente ou inválido.

### Otimização de Configuração

O endpoint de otimização ajusta iterativamente os parâmetros de uma configuração de loteria com base no histórico de sorteios, utilizando validação temporal para avaliar os resultados: cada sorteio é previsto apenas a partir dos sorteios anteriores a ele.

Os `validationDraws` sorteios mais recentes ficam fora do ajuste. Os parâmetros são ajustados nos sorteios mais antigos, e a configuração otimizada só é mantida se também superar a configuração inicial nos sorteios reservados, que ela nunca viu. Caso contrário, a configuração inicial é restaurada. Um ganho apenas nos sorteios de ajuste é, muito provavelmente, ruído.

A otimização parte dos valores atualmente armazenados na configuração e persiste os resultados ao final de cada iteração, permitindo que uma execução interrompida possa ser retomada a partir dos últimos parâmetros salvos.

A frequência local considera todos os sorteios, com pesos que caem pela metade a cada `recentHalfLife` sorteios no passado. Assim, nenhuma janela fixa precisa ser escolhida, e os pesos se adaptam gradualmente se o padrão dos sorteios mudar.

#### `POST /api/lottery/optimization/{lotteryConfigId}`

- **Request:** `lotteryConfigId` no path e o objeto abaixo no corpo.

```json
{
  "maxIterations": 20,
  "minimumImprovement": 0.01,
  "gamesPerDraw": 1,
  "randomSeed": 12345,
  "validationDraws": 300
}
```

Todos os campos possuem valores padrão no servidor e podem ser omitidos. `validationDraws` igual a `0` desativa a validação e ajusta em todos os sorteios.

- **Response `200 OK`:** a configuração armazenada e as pontuações, em acertos médios por jogo gerado, dos parâmetros iniciais e otimizados:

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
- **Erros:** `404 Not Found` para configuração inexistente, `422 Unprocessable Content` para histórico insuficiente (ao menos dois sorteios precisam restar para o ajuste) e `500` para falhas internas.

A otimização é experimental e não representa uma previsão dos resultados futuros nem garante aumento da probabilidade de acerto. Em sorteios justos, todas as combinações possuem a mesma probabilidade.

#### Formato de erro estruturado

As respostas de erro da aplicação utilizam o objeto:

```json
{
  "code": "NotFound",
  "type": 404,
  "message": "Resource not found."
}
```

## Model Context Protocol (MCP)

O servidor MCP disponibiliza funcionalidades de loteria por meio do endpoint `/mcp` para clientes compatíveis com MCP.

O servidor MCP e a API REST compartilham a mesma aplicação e lógica de domínio, evitando duplicação de regras de negócio.

## Executando a Aplicação

Execute a aplicação a partir da raiz do repositório:

```bash
dotnet run --project src/BrazilianLotteryPlatform
```

A aplicação utiliza o perfil HTTPS configurado no projeto.

## Executando os Testes

Execute os testes a partir da raiz do repositório:

```bash
dotnet test
```

## Contribuindo

Contribuições são bem-vindas!

Para contribuir com este projeto:

1. Faça um fork do repositório.
2. Crie uma branch para suas alterações.
3. Implemente suas alterações e certifique-se de que o projeto compile corretamente.
4. Execute os testes existentes e adicione novos testes quando aplicável.
5. Envie um Pull Request descrevendo suas alterações.

Para reportar bugs, solicitar funcionalidades ou esclarecer dúvidas, abra uma issue.

Ao contribuir, você concorda que suas contribuições serão licenciadas sob a mesma licença deste projeto.

## Licença

Este projeto está licenciado sob a licença MIT.
