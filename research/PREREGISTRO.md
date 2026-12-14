# Registro da pesquisa e pré-registros

Este arquivo é a exportação, em 13/12/2026, do documento de trabalho em que a pesquisa foi conduzida. Cada estudo tem uma seção de pré-registro, escrita antes do cálculo correspondente, com a previsão, a estatística e o critério de decisão, seguida do resultado. Todos os registros são do mesmo dia, então a data sozinha não mostra a ordem: a ordem está na sequência do texto e no histórico de versões do documento original. A hipótese ξ foi abandonada depois dos resultados, mas o registro fica aqui como documentação do processo. Os números finais e os scripts que os reproduzem estão em [README.md](README.md) e em `scripts/`.

A numeração das seções segue o documento original e difere da dos scripts: "Estudo preliminar" corresponde a `estudo1` e `estudo1b`, "Estudo preliminar 2" a `estudo2`, "Estudo preliminar 3" a `estudo3`, o teste principal (seções "Desenho do estudo", "Critérios de decisão" e "Resultado do teste principal") a `estudo4`, "Estudo 4" a `estudo5`, "Estudo 5" a `estudo6`, "Estudo 7" a `estudo7` e "Estudo 8" a `estudo8`.

Projeto ξ: dependência comum entre fontes aleatórias independentes


## Resumo

Esta tese testa se fontes aleatórias fisicamente independentes variam juntas mais do que o acaso permite. A causa comum que produziria essa dependência é chamada de ξ, sem nenhuma suposição sobre sua natureza física.

O teste compara, noite a noite, os desvios de três loterias mecânicas da Caixa sorteadas no mesmo estúdio (Mega-Sena, Quina e Lotofácil) e de duas fontes quânticas remotas: o NIST Randomness Beacon e um qubit supercondutor medido a cerca de 15 mK. O protocolo é registrado antes da análise e replicado em sorteios futuros.

## Pergunta e hipóteses

**Pergunta:** a correlação entre os desvios de fontes aleatórias independentes, medidos no mesmo intervalo de tempo, é maior que zero?

**Definição operacional:** ξ é um fator latente comum que induz correlação positiva entre os desvios padronizados de fontes aleatórias fisicamente independentes. A tese não afirma nada sobre a natureza de ξ (física, informacional ou quântica): testa apenas se o seu efeito existe.

- **H0:** ρ = 0 para todo par de fontes.
- **H1:** ρ > 0 (teste unilateral, com a direção fixada antes da coleta).

A hipótese trata da dependência entre fontes, e não do desvio de uma fonte isolada. Num sistema mecânico, a condição P(Y | ξ) ≠ P(Y) é trivialmente verdadeira, porque as condições iniciais do globo já são variáveis ocultas.

## Estado da arte e lacuna

A hipótese de dependência entre geradores aleatórios já foi testada com fontes eletrônicas. Com loterias mecânicas simultâneas, nenhum estudo publicado foi encontrado.

| Linha de pesquisa | O que testa | Resultado | Relação com ξ |
| --- | --- | --- | --- |
| [Global Consciousness Project](https://noosphere.princeton.edu/papers/pdf/GCP.JSE.B&N.2008.pdf) (1998–) | Correlação entre nós de uma rede mundial de geradores eletrônicos | Alega correlações anômalas; [análise independente](https://noosphere.princeton.edu/papers/Sep1101.pdf) não as encontrou | A hipótese mais próxima, mas só com fontes eletrônicas |
| [PEAR, réplica em 3 laboratórios](https://www.academia.edu/6873653/Mind_Machine_Interaction_Consortium_PortREG_Replication_Experiments) (2000) | Desvio de geradores sob intenção de operadores | Efeito uma ordem de grandeza menor que o original | Mesma família; fonte única, sem pares |
| [Estatística da loteria britânica](https://rss.onlinelibrary.wiley.com/doi/pdfdirect/10.1111/1467-985X.00056) (Haigh) e [EuroMillions](https://www.readkong.com/page/randomness-of-1034714) | Uniformidade e independência dentro de um jogo | Nenhuma evidência de não aleatoriedade | Não comparam jogos simultâneos |
| [BIG Bell Test](https://arxiv.org/abs/1805.04431v3) (2018) | Variáveis ocultas que ligam as escolhas de medição às partículas | Realismo local violado com cerca de 100 mil participantes | Restringe qualquer ξ que atue sobre resultados quânticos |

**Lacuna:** comparar loterias mecânicas sorteadas na mesma noite entre si e com uma fonte quântica certificada e remota.

## Desenho do estudo

O estudo mede um único número por fonte e por noite e testa se esses números estão correlacionados.

**Fontes**

| Fonte | Tipo | Formato | Pareamento |
| --- | --- | --- | --- |
| Mega-Sena | Mecânica, estúdio da Caixa | 6 de 60 | Data do sorteio |
| Quina | Mecânica, estúdio da Caixa | 5 de 80 | Data do sorteio |
| Lotofácil | Mecânica, estúdio da Caixa | 15 de 25 | Data do sorteio |
| [NIST Randomness Beacon](https://csrc.nist.gov/projects/interoperable-randomness-beacons) | Quântica, remota | 512 bits por minuto | Minuto de cada sorteio |
| Qubit supercondutor (IBM Quantum) | Quântica, criogênica (~15 mK) | n medições de um qubit em superposição | Horário de cada sorteio (só prospectivo) |

**Estatística primária** (única e fixada antes da análise): para cada loteria, a soma S dos números sorteados, padronizada pela média e pela variância teóricas de k números tirados sem reposição de 1 a N.

```latex
z = \frac{S - k(N+1)/2}{\sqrt{k(N-k)(N+1)/12}}
```

Para o beacon, z = (número de bits 1 − 256) / √128.

Para o qubit, z = (número de resultados 1 − n/2) / √(n/4). O qubit elimina praticamente todo o ruído térmico: se ξ aparecer nele, ξ não é térmica nem ambiental. Seus dados só existem daqui para frente, então entram apenas na fase prospectiva, com cada execução registrada com horário.

**Teste:** correlação de Pearson entre os z de cada par de fontes, noite a noite. O p-valor vem de 100 mil permutações das datas de uma das fontes, com correção de Holm para os 10 pares.

**Poder:** com cerca de 2.500 noites pareadas (número exato a confirmar), o erro-padrão de r é de cerca de 0,02. Uma correlação só é detectável com segurança (5σ) a partir de ρ ≈ 0,10.

## Critérios de decisão

As correlações entre loterias nunca foram calculadas. Por isso, o histórico serve como teste confirmatório, desde que o protocolo seja registrado antes. Os sorteios futuros servem como replicação.

| Resultado | Condição | Conclusão |
| --- | --- | --- |
| Evidência de ξ | p < 0,001 (unilateral, após Holm) num par que inclui uma fonte remota (beacon ou qubit), com a mesma direção nos 300 sorteios seguintes | Dependência comum que o ambiente local não explica |
| Causa local | Correlação só entre as loterias, sem correlação com as fontes remotas | Efeito do estúdio ou do procedimento, não ξ |
| Ausência de ξ detectável | IC 95% de ρ inteiro dentro de (−0,05; 0,05), por teste de equivalência ([Pawel et al.](https://arxiv.org/abs/2305.04587v2)) | Nenhum efeito de ξ com ρ ≥ 0,05 |
| Inconclusivo | Nenhuma das condições acima | Mais dados ou uma fonte com mais amostras |

Correlação retrospectiva sem replicação não conta como evidência.

## Limitações e fatores de confusão

O principal risco é confundir uma causa local com ξ. O desenho só separa as duas graças à fonte remota.

- **Ambiente compartilhado:** as três loterias usam o mesmo estúdio, os mesmos operadores e o mesmo horário. Uma correlação entre elas é atribuída primeiro a causa local.
- **Poder limitado:** só efeitos com ρ ≳ 0,10 são detectáveis. Os efeitos alegados pelo Global Consciousness Project são muito menores.
- **Aleatoriedade epistêmica:** os globos são sistemas clássicos caóticos. Desvios por peso ou desgaste das bolas são esperados e não são ξ. Não há metadados públicos sobre o jogo de bolas ou o globo usado em cada sorteio.
- **Sincronização:** o horário exato de cada sorteio precisa ser extraído das transmissões gravadas, com erro de cerca de um minuto.
- **Mudanças ao longo do histórico:** frequência de sorteios, equipamentos e regras mudaram desde 1996. A análise será estratificada por período.

## Estudo preliminar: mistura incompleta (pré-registro)

Registrado em 2026-12-13, antes de qualquer cálculo de frequência por final. Premissa: as frequências por final ainda não tinham sido examinadas. Se a posição inicial das bolas influenciar o resultado, a Mega-Sena não serve como fonte independente para o teste de ξ.

**Carga observada:** 10 canos com 6 bolas cada. O cano k guarda os números de final k (o cano 10 guarda o final 0). As bolas ficam paradas nessa ordem até o misturador girar. O coletor fica entre os canos 3 e 4, e a primeira bola sai por volta dos 7 s.

Correção posterior: numerando os canos de 1 a 10, o coletor fica entre os canos 5 e 6, e não entre o 3 e o 4. As duas previsões de localização (coletor e gravidade) apontam então para os finais 5 e 6, que saíram um pouco abaixo do esperado (z ≈ −1,1). O excesso dos finais 3 e 4 não tem relação com a posição do coletor. O teste primário, de suavidade, não depende dessa posição e não muda.

**Previsões:**

1. **Primária:** os desvios de frequência por final variam de forma suave ao longo da ordem física dos canos. Estatística: soma dos quadrados das diferenças entre canos vizinhos. O p-valor vem de todas as permutações da ordem dos canos. A hipótese nula é rejeitada se p < 0,01.
1. **Secundária (localização):** o pico fica nos finais 5 e 6 (gravidade) ou nos finais 3 e 4 (coletor). Análise descritiva.
1. **Secundária (decaimento):** o efeito é maior na primeira bola extraída do que nas seguintes, se o histórico preservar a ordem de extração.

**Dados:** todos os concursos da Mega-Sena disponíveis até esta data. Os concursos seguintes servem como replicação.

## Resultado do estudo preliminar

O teste primário não encontrou estrutura posicional: p = 0,34. Os dados cobrem 3.091 concursos (18.546 bolas). O histórico guarda os números em ordem crescente, então a previsão de decaimento não pôde ser testada.

| Cano | Final | Observado | Desvio | z |
| --- | --- | --- | --- | --- |
| 1 | 1 | 1.801 | −54 | −1,31 |
| 2 | 2 | 1.836 | −19 | −0,46 |
| 3 | 3 | 1.933 | +78 | +1,92 |
| 4 | 4 | 1.912 | +57 | +1,40 |
| 5 | 5 | 1.809 | −46 | −1,12 |
| 6 | 6 | 1.844 | −11 | −0,26 |
| 7 | 7 | 1.878 | +23 | +0,57 |
| 8 | 8 | 1.842 | −13 | −0,31 |
| 9 | 9 | 1.804 | −51 | −1,24 |
| 10 | 0 | 1.887 | +32 | +0,79 |

Esperado: 1.854,6 por final. Uniformidade geral: χ² = 10,3 com 9 graus de liberdade, p = 0,32.

- **Primária (suavidade):** p = 0,34 contra todas as 3.628.800 ordens dos canos. Não rejeitada.
- **Localização:** os finais 3 e 4 (coletor) somam 3.845 bolas, contra 3.709 esperadas (z ≈ +2,5). Os finais 5 e 6 (gravidade) somam 3.653 (z ≈ −1,0).
- **Estabilidade:** o excesso nos finais 3 e 4 vem quase todo da primeira metade do histórico (z de +1,9 e +1,8). Na segunda metade, os z caem para +0,8 e +0,2.

O excesso nos finais 3 e 4 foi uma de duas direções candidatas e enfraquece com o tempo. Ele é compatível com o acaso. Também seria compatível com um procedimento antigo que mudou, mas isso precisa ser verificado. Confirmá-lo só com sorteios futuros exigiria cerca de 4.000 concursos. Os caminhos viáveis são verificar se o equipamento ou a carga mudaram por volta do concurso 1.500 e observar a mistura das cores nos vídeos.

**Correção de período (análise exploratória, feita depois do resultado):** a carga por canos só começou em 2009. O primeiro concurso de 2009 é o 1.036, de 3 de janeiro.

| Período | Concursos | p (suavidade) | z finais 3 e 4 | z finais 5 e 6 |
| --- | --- | --- | --- | --- |
| Antes da carga por canos (1–1.035) | 1.035 | 0,13 | +2,52 | −1,96 |
| Com carga por canos (1.036–3.091) | 2.056 | 0,24 | +1,41 | +0,07 |

No período em que o mecanismo existe, nenhum teste é significativo. O excesso nos finais 3 e 4 é mais forte _antes_ de 2009, quando a carga por canos ainda não existia, e por isso não pode ser atribuído a ela. Conclusão: nenhuma evidência de mistura incompleta. Para o teste de ξ, só entram os concursos a partir do 1.036.

**Por era de equipamento (exploratório):** os marcos usados são os inícios de 2009 (concurso 1.036), 2014 (concurso 1.561) e 2019 (concurso 2.111). Os meses exatos das trocas não são conhecidos. O mesmo teste de suavidade foi aplicado aos finais (ordem dos canos) e às dezenas (01–10, 11–20…).

| Era | Equipamento | Concursos | p finais | p dezenas |
| --- | --- | --- | --- | --- |
| Antes de 2009 | Desconhecido | 1.035 | 0,13 | 0,01 |
| 2009–2013 | Repositórios alinhados, liberação manual | 525 | 0,55 | 0,07 |
| 2014–2018 | Transição | 550 | 0,82 | 0,57 |
| 2019–hoje | Acrílico com pás, carga automática | 981 | 0,12 | 0,47 |

Por final, nenhuma era mostra estrutura, então não há efeito da carga por canos. Por dezena, a era anterior a 2009 mostra uma tendência: as dezenas mais altas saem um pouco mais (z de −1,1 na primeira a +0,9 na última). Foram 8 testes, e corrigido por isso o p = 0,01 vira cerca de 0,08. Não há como replicar, porque o equipamento não existe mais. Só vale investigar se houver um mecanismo conhecido, por exemplo carga por dezena antes de 2009.

**Decaimento (previsão 3, testada depois com a ordem de extração do LotoGestão):** nos 2.056 concursos desde 2009, a primeira bola não mostra estrutura por cano (p de suavidade = 0,26; z dos finais 3 e 4 = +0,10). Nenhuma posição de extração mostra o padrão previsto. Não há decaimento, porque não há efeito inicial.

## Estudo preliminar 2: intenção coletiva dos apostadores (pré-registro)

Registrado em 2026-12-13, antes do cálculo. Milhões de pessoas assistem ao sorteio desejando os próprios números. Esses desejos só não se anulam onde as apostas se concentram, e a concentração mais conhecida é nas datas (1 a 31).

**Previsão:** se a intenção coletiva influenciar o sorteio, a proporção de números de 1 a 31 entre os sorteados supera 31/60 (51,7%). O teste é unilateral, com todos os 3.091 concursos, e rejeita a hipótese nula se p < 0,01.

**Resultado:** dos 18.546 números sorteados, 9.488 estavam entre 1 e 31 (51,2%), contra 9.582 esperados (51,7%). Isso dá z = −1,45 e p unilateral = 0,93. O desvio vai na direção oposta à prevista, e a hipótese da intenção coletiva não é sustentada.

## Estudo preliminar 3: Mega da Virada (pré-registro)

Registrado em 2026-12-13, antes do cálculo. A Mega da Virada reúne a maior massa de atenção simultânea do ano. São 18 edições (concursos 1.035 a 2.955), todas conferidas contra o banco de dados.

**Previsões:**

1. **Primária (desvio sem direção):** os sorteios da Virada são mais extremos que os comuns. Estatística: média de z² da soma padronizada nas 18 edições. O p-valor vem de 100 mil sorteios aleatórios de 18 concursos comuns. A hipótese nula é rejeitada se p < 0,01.
1. **Secundária (intenção):** a proporção de números de 1 a 31 na Virada supera 31/60.

**Poder:** com 18 sorteios, só um efeito muito grande seria detectável, várias vezes maior que o efeito médio por evento alegado pelo GCP (z ≈ 0,3). Um resultado nulo aqui não descarta efeitos pequenos.

**Resultado:** nenhuma das previsões se confirmou. A média de z² na Virada foi 0,96, contra 1 esperado ao acaso (p = 0,47). Os sorteios da Virada são tão comuns quanto os outros. Entre os 108 números sorteados na Virada, 53 estavam entre 1 e 31 (49%), contra 55,8 esperados (z = −0,56).

## Resultado do teste principal: loterias simultâneas

Não há correlação entre loterias sorteadas na mesma noite. Fonte dos dados: históricos abertos do [LotoGestão](https://lotogestao.com.br/api/) (CC BY 4.0). A Mega-Sena deles confere com o banco local em todos os 3.091 concursos. A Mega-Sena entra a partir do concurso 1.036. O beacon e o qubit ainda não foram incluídos.

| Par | Noites | Período | r | IC 95% | p (unilateral) | p (Holm) |
| --- | --- | --- | --- | --- | --- | --- |
| Mega-Sena × Quina | 1.967 | 2009–2026 | +0,020 | −0,024 a +0,064 | 0,18 | 0,55 |
| Mega-Sena × Lotofácil | 1.188 | 2009–2026 | +0,023 | −0,034 a +0,079 | 0,22 | 0,55 |
| Quina × Lotofácil | 3.432 | 2005–2026 | +0,012 | −0,021 a +0,046 | 0,24 | 0,55 |

Pelos critérios registrados, nenhum par indica ξ nem causa local. O par Quina × Lotofácil passa no teste de equivalência: o IC 95% fica inteiro dentro de (−0,05; 0,05), o que descarta ξ com ρ ≥ 0,05 entre essas duas fontes. Os pares com a Mega-Sena têm menos noites e ficam inconclusivos quanto a efeitos entre 0,05 e 0,08, mas descartam efeitos maiores que isso.

## Estudo 4: GCP, eventos agendados versus imprevisíveis (pré-registro)

Registrado em 2026-12-13, antes de classificar os eventos e de olhar os z. Dados: a tabela oficial de resultados do GCP ([global-mind.org/results.html](https://global-mind.org/results.html)), com os 500 eventos formais e o z publicado para cada um. Ficam de fora os 13 eventos marcados com asterisco, que o próprio projeto exclui.

**Hipótese:** o efeito relatado pelo GCP depende da imprevisibilidade do evento, e não do tipo de emoção.

**Classificação:** feita só pelo nome e pela data, sem ver o z.

- **Agendado:** o momento era conhecido com antecedência (feriados, Ano Novo, festas religiosas, meditações e orações marcadas, cerimônias, funerais, posses, eleições, esportes, cúpulas, eclipses, discursos e veredictos anunciados).
- **Imprevisível:** o momento não era conhecido (atentados, desastres naturais, acidentes, mortes súbitas, tiroteios, anúncios inesperados).
- **Ambíguo:** os casos que não dá para decidir pelo nome. Ficam fora do teste.

**Teste:** diferença entre o z médio dos eventos imprevisíveis e o dos agendados, unilateral (imprevisível maior). O p-valor vem de 100 mil permutações dos rótulos. A hipótese nula é rejeitada se p < 0,01.

**Limite conhecido:** nos eventos imprevisíveis, a janela de análise foi escolhida depois do fato. Por isso, um resultado positivo não separa a imprevisibilidade da liberdade de análise. Um resultado negativo pesa contra as duas.

**Resultado:** a hipótese não se confirma. Os eventos imprevisíveis não têm z maior que os agendados.

| Grupo | Eventos | z médio | Stouffer Z |
| --- | --- | --- | --- |
| Agendados | 251 | 0,336 | 5,33 |
| Imprevisíveis | 213 | 0,294 | 4,29 |
| Ambíguos (fora do teste) | 36 | 0,458 | 2,75 |
| Todos | 500 | 0,327 | 7,31 |

A diferença entre imprevisíveis e agendados é de −0,04, com p unilateral = 0,67. O total reproduz exatamente o resultado oficial do GCP (Stouffer Z = 7,31), o que confirma que a tabela foi lida corretamente. O desvio relatado pelo GCP aparece com a mesma intensidade em meditações marcadas e em catástrofes repentinas. A surpresa não explica o efeito, e a escolha da janela depois do fato também não, porque os eventos agendados tiveram a janela definida antes de acontecerem.

## Estudo 5: loterias nos dias de eventos do GCP (pré-registro)

Registrado em 2026-12-13, antes do cálculo. Se o GCP detecta uma variável universal, os sorteios feitos nas datas dos 500 eventos formais devem diferir dos sorteios das outras datas do mesmo período (de 07/08/1998 a 12/12/2015). Entram Mega-Sena, Quina e Lotofácil, todos os concursos do período, cada um com z da soma padronizada.

1. **Primária:** a média de z² dos sorteios em datas de evento é maior que nas outras datas. O p-valor (unilateral) vem de 100 mil sorteios aleatórios do mesmo número de datas dentro do período, e o critério é p < 0,01.
1. **Secundária:** a correlação entre loterias sorteadas na mesma noite é maior em datas de evento.

Limite: o GCP lista só a data de cada evento, e não a janela. O sorteio pode ter acontecido antes ou depois do momento crítico.

**Resultado:** o critério registrado (p < 0,01) não foi atingido. Foram 6.459 sorteios no período, 522 deles em 338 datas de evento.

| Medida | Datas de evento | Outras datas |
| --- | --- | --- |
| z² médio, todas as loterias | 1,067 | 0,959 |
| z² médio, Mega-Sena (139 sorteios) | 1,212 | 0,943 |
| z² médio, Quina (293 sorteios) | 1,011 | 0,970 |
| z² médio, Lotofácil (90 sorteios) | 1,025 | 0,947 |

Primária: p unilateral = 0,036. Há uma tendência na direção prevista, puxada pela Mega-Sena, mas ela fica abaixo do limiar fixado. Secundária: a correlação entre loterias não é maior em datas de evento (todas as diferenças são negativas ou nulas). Por exemplo, Mega × Quina dá r = −0,04 em 108 noites de evento, contra −0,00 nas outras. Conclusão: sem evidência confirmatória. O resultado de 0,036 não pode ser replicado com a lista atual, porque a série formal do GCP terminou em 2015.

**Replicação com o GCP 2.0 (registrada antes do cálculo):** o [registro de hipóteses do GCP 2.0](https://www.gcp2.net/research/hypothesis-registry) lista 23 eventos, de 28/06/2023 a 10/10/2024, com horário e duração. Aplica-se o mesmo teste primário, com a mesma regra: datas cobertas pela janela de cada evento, comparadas com as outras datas de 28/06/2023 a 11/10/2024. Como análise secundária, ficam só os sorteios cujo horário (por volta de 20h em Brasília, 23h UTC) cai dentro da janela. Com tão poucos eventos, o teste só detectaria um efeito grande.

**Resultado da replicação:** a tendência do GCP 1 não se repete. Houve 70 sorteios em 30 datas de evento. O z² médio foi 0,953 nas datas de evento e 0,967 nas outras (p unilateral = 0,52). Nos 27 sorteios feitos dentro da janela de um evento, o z² médio foi 0,85, abaixo do esperado ao acaso. Nos 5 sorteios da Mega-Sena dentro da janela, foi 0,54. O p = 0,036 do GCP 1 não se sustenta numa lista de eventos independente.

## Estudo 7: frequência recente com decaimento (pré-registro)

Registrado em 2026-12-13, antes do cálculo. Testa a heurística do repositório brazilian-lottery-platform (Mega-Sena, `RecentHalfLife = 300`). Para cada concurso t, o peso de cada número é a soma das suas aparições nos concursos anteriores, cada uma multiplicada por 0,5^(idade/300), em que idade é o número de concursos entre ela e t − 1.

**Previsão:** os números sorteados em t têm peso acima da mediana, ou seja, os números "quentes" saem mais. Estatística: percentil médio, entre os 60 números, dos 6 sorteados em t (0,5 esperado ao acaso). Unilateral, concursos 301 a 3.091 (com pelo menos 300 concursos de histórico), critério p < 0,01. Secundária: quantos dos 6 sorteados estavam entre os 6 de maior peso (0,6 por concurso esperado ao acaso).

**Resultado:** o critério registrado foi atingido. Nos 2.791 concursos testados, o percentil médio dos números sorteados foi 0,5054, contra 0,5 ao acaso (z = +2,55; p unilateral = 0,005). Em 300 históricos simulados ao acaso, um z tão alto apareceu em 0,3% dos casos, o que confirma a calibração. Secundária: 1.734 acertos entre os 6 de maior peso, contra 1.675 esperados (z = +1,60).

**Diagnóstico (exploratório):** o efeito não é de recência. Ele é igual ou maior com meias-vidas longas (z = +2,81 com 1.000) e sem decaimento algum (z = +2,47). Também aparece com o tempo invertido, ou seja, quando os pesos vêm de sorteios futuros (z = +2,61). Essa é a assinatura de um desequilíbrio persistente entre os 60 números, e não de números "quentes". O desequilíbrio se repete entre as eras 2009–2018 e 2019–2026 (correlação das frequências por número: r = +0,38, p = 0,003, ou cerca de 0,009 corrigido para 3 comparações), mas não entre o período anterior a 2009 e os seguintes (r ≈ −0,03).

**Leitura:** é o primeiro candidato a viés físico da Mega-Sena. Alguns números parecem sair um pouco mais de forma estável desde 2009, o que é compatível com uma diferença sutil entre as bolas ou no equipamento. Não é ξ, porque não envolve outras fontes, e o efeito é minúsculo. Ressalvas: a heurística foi proposta por quem já a usava e talvez já a tivesse testado nestes dados, então o caráter confirmatório fica enfraquecido. A confirmação exige sorteios futuros, e com o tamanho deste efeito seriam necessários muitos anos.

## Estudo 8: efeito com atraso de 50 dias (pré-registro)

Registrado em 2026-12-13, antes do cálculo. Motivação: o concurso 309 da Mega-Sena (31/10/2001) repetiu 5 dos 6 números do concurso anterior, 50 dias depois do 11 de setembro. Como foi esse caso que sugeriu o atraso, o concurso 309 fica fora do teste.

**Desenho:** entram os sorteios de Mega-Sena, Quina e Lotofácil feitos entre 47 e 53 dias depois de algum dos 500 eventos formais do GCP 1, comparados com os sorteios das outras datas, de 07/08/1998 a 31/01/2016.

1. **Primária:** os sorteios na janela repetem mais números do sorteio anterior da mesma loteria. A medida é a contagem de repetições padronizada pela distribuição hipergeométrica de cada jogo. O p-valor (unilateral) vem de 100 mil sorteios aleatórios do mesmo número de datas, e o critério é p < 0,01.
1. **Secundária:** a média de z² da soma é maior na janela.

**Resultado:** a hipótese não se sustenta. Dos 6.534 sorteios do período, 2.766 caíram na janela de 47 a 53 dias depois de algum evento: 42% das datas, porque os eventos eram frequentes. A repetição padronizada média foi −0,007 na janela e −0,031 fora (p unilateral = 0,17). O z² médio foi 0,956 na janela e 0,975 fora (p = 0,72). Na Mega-Sena, os sorteios da janela repetiram até um pouco menos que os demais. O concurso 309 é um evento raro isolado, e não parte de um padrão.

**Variação com 21 dias (registrada antes do cálculo):** o mesmo desenho, com a janela de 18 a 24 dias depois de cada evento. São dois atrasos testados, então o critério passa a ser p < 0,005 em cada um (correção de Bonferroni).

**Resultado com 21 dias:** também nulo. Caíram na janela 2.783 sorteios. A repetição padronizada média foi −0,023 na janela e −0,019 fora (p = 0,57). O z² médio foi 0,996 na janela e 0,945 fora (p = 0,057), longe do critério corrigido de 0,005. Na Mega-Sena, os sorteios da janela repetiram menos que os demais.

## Medida do caos (estudo complementar)

A contraparte de ξ é o caos do próprio dispositivo: o quanto o resultado depende das condições iniciais. Esse caos não pode ser medido nos sorteios da Caixa. Só um globo próprio, instrumentado, permite medi-lo.

- **Expoente de Lyapunov (λ):** filmar o globo em alta velocidade, rastrear as bolas e medir a taxa com que duas trajetórias próximas se afastam. Disso sai o horizonte de previsibilidade t*, em que L é o tamanho do globo e δ a incerteza inicial.
- **Tempo de mistura:** repetir o sorteio sempre com a mesma ordem de carga das bolas, variando a duração do giro. Com giro curto, o resultado ainda depende da ordem de carga. O tempo a partir do qual a distribuição fica uniforme mede a mistura.
- **Uso para ξ:** a duração do giro funciona como dose. Um viés que diminui com mais mistura é mecânico. Um efeito de ξ não deveria depender do grau de mistura.

```latex
t^{*} \approx \frac{1}{\lambda}\,\ln\frac{L}{\delta}
```

Há precedente para esse tipo de medida: um estudo pré-registrado com [350.757 lançamentos de moeda](https://arxiv.org/abs/2310.04153) confirmou um viés previsto por um modelo mecânico. A moeda caiu com a face inicial para cima em 50,8% das vezes.

## Etapas de execução

1. Baixar os históricos da Caixa e montar a base pareada por data, com o horário de cada sorteio.
1. Redigir o protocolo (estatística, testes, limiares) e registrá-lo no [OSF](https://osf.io) antes de calcular qualquer correlação.
1. Validar o código com dados simulados: sob H0 e com ρ conhecido sob H1.
1. Rodar a análise confirmatória no histórico.
1. Fazer a replicação prospectiva nos 300 sorteios seguintes, com as medições do qubit agendadas no horário de cada sorteio.
1. Redigir o artigo, inclusive se o resultado for nulo.

## Referências

- Bancel, P.; Nelson, R. (2008). [The GCP Event Experiment: Design, Analytical Methods, Results](https://noosphere.princeton.edu/papers/pdf/GCP.JSE.B&N.2008.pdf). Journal of Scientific Exploration 22(3).
- May, E. C.; Spottiswoode, S. J. P. [Global Consciousness Project: An Independent Analysis of the 11 September 2001 Events](https://noosphere.princeton.edu/papers/Sep1101.pdf).
- Jahn, R. et al. (2000). [Mind/Machine Interaction Consortium: PortREG Replication Experiments](https://www.academia.edu/6873653/Mind_Machine_Interaction_Consortium_PortREG_Replication_Experiments). Journal of Scientific Exploration.
- Haigh, J. [The Statistics of the National Lottery](https://rss.onlinelibrary.wiley.com/doi/pdfdirect/10.1111/1467-985X.00056). Journal of the Royal Statistical Society, Series A.
- [Randomness of EuroMillions Draws](https://www.readkong.com/page/randomness-of-1034714). Centre for the Study of Gambling, University of Salford.
- The BIG Bell Test Collaboration (2018). [Challenging local realism with human choices](https://arxiv.org/abs/1805.04431v3). Nature.
- NIST. [Interoperable Randomness Beacons](https://csrc.nist.gov/projects/interoperable-randomness-beacons).
- Pawel, S. et al. [Replication of "null results": Absence of evidence or evidence of absence?](https://arxiv.org/abs/2305.04587v2)
