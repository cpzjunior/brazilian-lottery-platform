# Pesquisa ξ: dependência comum entre fontes aleatórias

Esta pasta reúne os dados, os scripts e os resultados da investigação que testou se fontes aleatórias independentes, em especial as loterias da Caixa, variam juntas mais do que o acaso permite. A ideia nasceu da leitura sobre o [Global Consciousness Project](https://global-mind.org/) (GCP), que afirma ter encontrado correlações entre geradores aleatórios durante eventos de grande comoção mundial.

A análise foi feita com o auxílio do Claude (Anthropic).

## Hipótese

ξ é um fator latente comum que induziria correlação positiva entre os desvios padronizados de fontes aleatórias fisicamente independentes, medidos no mesmo intervalo de tempo. A pesquisa não faz nenhuma suposição sobre a natureza de ξ (física, informacional ou quântica). Ela testa apenas se o efeito existe.

- H0: ρ = 0 entre todo par de fontes.
- H1: ρ > 0, teste unilateral.

## Protocolo

Cada estudo teve a previsão, a estatística e o limiar de decisão registrados antes do cálculo. Os registros completos estão em [PREREGISTRO.md](PREREGISTRO.md). O critério padrão foi p < 0,01. As análises feitas depois de ver algum resultado estão marcadas como exploratórias nos scripts e na tabela abaixo.

A estatística principal das loterias é a soma dos números de cada sorteio, padronizada pela média e pela variância teóricas de k números tirados sem reposição de 1 a N:

```
z = (S - k(N+1)/2) / sqrt(k(N-k)(N+1)/12)
```

## Resultados

| Estudo | Pergunta | Resultado |
| --- | --- | --- |
| Validação | A fonte de dados confere com o banco local? | 3.091 de 3.091 concursos idênticos |
| 1. Mistura no globo | A posição inicial nos dez canos deixa assinatura nos finais? | Não. p = 0,35 (suavidade); qui-quadrado p = 0,32 |
| 1. Localização | Os finais dos canos sobre o coletor (5 e 6) saem mais? | Não. Ficaram um pouco abaixo do esperado (z = -1,1) |
| 1. Finais 3 e 4 (exploratório) | O maior desvio individual tem explicação? | 3.845 contra 3.709 esperados (z = +2,6), concentrado antes de 2009, quando a carga por canos não existia. Desde 2009, z = +1,4 |
| 1. Decaimento | A primeira bola extraída mostra viés? | Não. p = 0,26 |
| 1b. Eras de equipamento (exploratório) | Há estrutura por final ou por dezena em alguma era? | Por final, nenhuma. Por dezena, p = 0,01 antes de 2009, cerca de 0,08 corrigido para 8 testes |
| 2. Intenção coletiva | Números de 1 a 31 saem mais? | Não. 9.488 contra 9.582 esperados (z = -1,45) |
| 3. Mega da Virada | As 18 edições são mais extremas? | Não. Média de z² = 0,96 (p = 0,47) |
| 4. Teste principal de ξ | Loterias sorteadas na mesma noite variam juntas? | Não. r entre +0,01 e +0,02 em 1.188 a 3.432 noites (p Holm = 0,55). Quina x Lotofácil passa no teste de equivalência: ρ < 0,05 |
| 5. GCP, imprevisibilidade | Eventos imprevisíveis têm efeito maior? | Não. z médio 0,29 (imprevisíveis) contra 0,34 (agendados), p = 0,67. O total reproduz o Stouffer oficial de 7,31 |
| 6. Loterias em datas do GCP 1 | Sorteios em datas de evento são mais extremos? | Tendência, mas abaixo do critério: z² 1,067 contra 0,959 (p = 0,036). Correlações entre loterias não aumentam |
| 6. Replicação com o GCP 2.0 | A tendência se repete com 23 eventos novos? | Não. z² 0,953 contra 0,967 (p = 0,52) |
| 7. Frequência recente com decaimento (heurística do repositório) | Números com mais aparições recentes, meia-vida de 300 concursos, saem mais? | Sim, pelo critério registrado: percentil médio 0,5054 (z = +2,55, p = 0,005). O diagnóstico mostra que não é recência: o efeito persiste sem decaimento e com o tempo invertido. É um desequilíbrio estável entre os 60 números desde 2009 (r = +0,38 entre 2009-2018 e 2019-2026). Efeito minúsculo, sem confirmação prospectiva |
| 8. Atraso de 50 e 21 dias (inspirado no concurso 309, 50 dias após o 11 de setembro) | Sorteios cerca de 50 ou 21 dias depois de eventos do GCP repetem mais números do sorteio anterior? | Não. 50 dias: -0,007 na janela contra -0,031 fora (p = 0,17). 21 dias: -0,023 contra -0,019 (p = 0,57). Critério corrigido p < 0,005. O concurso 309 ficou fora do teste |

Conclusão: nenhum estudo encontrou evidência de ξ. O único sinal próximo do limiar (estudo 6, GCP 1) não se repetiu na replicação com eventos independentes. A Mega-Sena não mostra os vieses estruturados que foram testados (por final, por dezena, por posição de extração), mas o estudo 7 encontrou um candidato a viés físico: um desequilíbrio pequeno e estável entre números específicos desde 2009. Ele ainda precisa de confirmação com sorteios futuros.

## Limitações

- As loterias são sistemas mecânicos clássicos; o efeito relatado pelo GCP é medido segundo a segundo em geradores eletrônicos e é muito menor do que este desenho consegue detectar. Um resultado nulo aqui descarta efeitos fortes, não efeitos sutis.
- As três loterias usam o mesmo estúdio. Uma correlação entre elas seria atribuída primeiro a uma causa local. Fontes remotas (NIST Randomness Beacon, qubit criogênico) foram planejadas e não incluídas.
- O GCP 1 informa só a data de cada evento, e não a janela de análise. O GCP 2.0 informa a janela, mas tem apenas 23 eventos.
- As datas de troca de equipamento da Mega-Sena (2009, 2014, 2019) são aproximadas pelo primeiro concurso de cada ano.

## Estrutura

```
research/
  data/
    lotogestao/        históricos de Mega-Sena, Quina e Lotofácil
    gcp/
      gcp1_eventos.csv         500 eventos formais do GCP 1 com o z publicado
      gcp1_classificacao.csv   classificação às cegas: agendado, imprevisível, ambíguo
      gcp2_eventos.csv         23 eventos do registro do GCP 2.0 (UTC)
  scripts/             um script por estudo, mais common.py e rodar_todos.py
  results/             saídas geradas pelos scripts
```

## Como reproduzir

Requer Python 3.10 ou superior.

```
pip install -r research/requirements.txt
python research/scripts/rodar_todos.py
```

Os resultados são gravados em `research/results/`. As permutações usam sementes fixas, então os números se repetem exatamente. A execução completa leva menos de um minuto.

## Fontes e licenças

- Históricos das loterias: dados abertos do [LotoGestão](https://lotogestao.com.br/api/), licença CC BY 4.0.
- Eventos e z do GCP 1: tabela pública de resultados em [global-mind.org/results.html](https://global-mind.org/results.html). Os 13 eventos marcados com asterisco pelo próprio projeto foram excluídos.
- Eventos do GCP 2.0: registro de hipóteses em [gcp2.net/research/hypothesis-registry](https://www.gcp2.net/research/hypothesis-registry), consultado em 13/12/2026.
- Referências usadas na interpretação: Bancel e Nelson (2008), *The GCP Event Experiment*; May e Spottiswoode, *Global Consciousness Project: An Independent Analysis of the 11 September 2001 Events*; Bancel (2017), *Searching for Global Consciousness: A 17-Year Exploration*.
