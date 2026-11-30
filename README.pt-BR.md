🇺🇸 [English](README.md) | 🇧🇷 [Português](README.pt-BR.md)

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

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/health` | Retorna o status de saúde da aplicação e o timestamp atual em UTC. |

### Configuração de Loteria

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/lottery/config` | Recupera todas as configurações de loteria. |
| GET | `/api/lottery/config/{id}` | Recupera uma configuração de loteria pelo identificador. |
| POST | `/api/lottery/config` | Cria uma configuração de loteria. |
| PUT | `/api/lottery/config` | Atualiza uma configuração de loteria. |
| DELETE | `/api/lottery/config/{id}` | Exclui uma configuração de loteria. |

### Histórico de Loterias

Todas as operações de histórico são vinculadas ao identificador da configuração de loteria (`lotteryConfigId`).

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/lottery/history/{lotteryConfigId}` | Recupera todo o histórico de sorteios da configuração. |
| GET | `/api/lottery/history/{lotteryConfigId}/{draw}` | Recupera um sorteio específico. |
| GET | `/api/lottery/history/{lotteryConfigId}/latest` | Recupera o sorteio mais recente. |
| POST | `/api/lottery/history/{lotteryConfigId}` | Adiciona um registro de sorteio. |
| PUT | `/api/lottery/history/{lotteryConfigId}` | Atualiza um registro de sorteio. |
| DELETE | `/api/lottery/history/{lotteryConfigId}/{draw}` | Exclui um sorteio específico. |
| POST | `/api/lottery/history/{lotteryConfigId}/import` | Importa e substitui todo o histórico da configuração utilizando o provedor externo. |

### Jogos

Os endpoints de jogos concentram a geração de combinações e o cálculo da distribuição de bilhetes com base em um orçamento.

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/lottery/game/generate/{lotteryConfigId}` | Gera jogos com base nos critérios definidos pelo usuário. Caso o histórico da configuração esteja vazio, realiza a importação inicial antes da geração. |
| POST | `/api/lottery/game/budget/distribution/{lotteryConfigId}` | Calcula as quantidades e os tamanhos dos bilhetes para um determinado orçamento, minimizando o número de bilhetes físicos. Não gera números. |
| POST | `/api/lottery/game/budget/generate/{lotteryConfigId}` | Calcula a distribuição dos bilhetes e gera os jogos correspondentes. |

### Otimização de Configuração

O endpoint de otimização ajusta iterativamente os parâmetros de uma configuração de loteria com base no histórico de sorteios, utilizando validação temporal para avaliar os resultados.

A otimização parte dos valores atualmente armazenados na configuração e persiste os resultados ao final de cada iteração, permitindo que uma execução interrompida possa ser retomada a partir dos últimos parâmetros salvos.

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/lottery/optimization/{lotteryConfigId}` | Otimiza os parâmetros da configuração de loteria com base no histórico de sorteios. |

O corpo da requisição permite configurar os limites de execução e os critérios de convergência:

```json
{
  "maxIterations": 20,
  "minimumImprovement": 0.0001,
  "convergenceTolerance": 0.001,
  "integerConvergenceTolerance": 1,
  "gamesPerDraw": 1,
  "randomSeed": 12345
}
```

A otimização é experimental e não representa uma previsão dos resultados futuros nem garante aumento da probabilidade de acerto. Em sorteios justos, todas as combinações possuem a mesma probabilidade.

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