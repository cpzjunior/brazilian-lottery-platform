🇺🇸 [English](README.md) | 🇧🇷 [Português](README.pt-BR.md)

# Plataforma de Loterias Brasileiras

Uma aplicação .NET 10 para gerenciar dados de loterias brasileiras, gerar jogos e disponibilizar acesso por meio de APIs REST e do Model Context Protocol (MCP).

A plataforma não realiza apostas, não compra bilhetes e não participa de concursos. Seu propósito é disponibilizar dados, calcular distribuições de jogos com base em orçamentos e gerar combinações numéricas.

A geração de jogos não aumenta a probabilidade estatística de uma combinação ser sorteada. Em um sorteio justo, cada combinação possui a mesma probabilidade, e os concursos são eventos independentes: resultados anteriores não influenciam resultados futuros.

## Endpoints da API REST

### Health

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/health` | Retorna o status de health da aplicação e o timestamp atual em UTC. |

### Configuração de Loteria

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/lottery/config` | Recupera todas as configurações de loteria. |
| GET | `/api/lottery/config/{id}` | Recupera uma configuração de loteria pelo identificador. |
| POST | `/api/lottery/config` | Cria uma configuração de loteria. |
| PUT | `/api/lottery/config/{id}` | Atualiza uma configuração de loteria. |
| DELETE | `/api/lottery/config/{id}` | Exclui uma configuração de loteria. |

### Histórico de Loterias

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/lottery/history/{lotteryType}` | Recupera todo o histórico de sorteios. |
| GET | `/api/lottery/history/{lotteryType}/{drawId}` | Recupera um sorteio específico. |
| GET | `/api/lottery/history/latest/{lotteryType}` | Recupera o sorteio mais recente. |
| POST | `/api/lottery/history/{lotteryType}` | Adiciona ou atualiza os resultados dos sorteios. |
| POST | `/api/lottery/history/import/{lotteryType}` | Importa o histórico de sorteios a partir de um arquivo CSV. |

### Geração de Jogos

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/lottery/game/generate/{lotteryType}` | Gera jogos com base em critérios definidos pelo usuário. |

### Distribuição de Jogos Baseada em Orçamento

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/lottery/game/budget/distribution/{lotteryType}` | Calcula as quantidades e os tamanhos dos bilhetes para um determinado orçamento, minimizando o número de bilhetes físicos. Não gera números. |
| POST | `/api/lottery/game/budget/generate/{lotteryType}` | Calcula a distribuição dos bilhetes e gera os jogos correspondentes. |

## Model Context Protocol (MCP)

O servidor MCP disponibiliza funcionalidades de loteria por meio do endpoint `/mcp` para clientes compatíveis com MCP.

O servidor MCP e a API REST compartilham a mesma aplicação e lógica de domínio.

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