"""Estudo 8: efeito com atraso de 50 dias (e variação de 21 dias) após eventos do GCP 1.

Motivação: o concurso 309 da Mega-Sena (31/10/2001) repetiu 5 números do 308,
50 dias depois do 11 de setembro. O 309 fica fora do teste.
Janela: sorteios entre 47 e 53 dias depois de algum evento. Período: 07/08/1998 a 31/01/2016.
Primária: repetições em relação ao sorteio anterior da mesma loteria, padronizadas
(hipergeométrica), maiores na janela. 100 mil sorteios aleatórios de datas; p < 0,01.
Secundária: média de z² da soma maior na janela.
"""
import numpy as np
import pandas as pd
from common import carregar, z_soma, datas_gcp1, JOGOS, salvar

lo, hi = pd.Timestamp("1998-08-07"), pd.Timestamp("2016-01-31")


def montar_janela(atraso):
    j = set()
    for d in datas_gcp1():
        j.update(pd.date_range(d + pd.Timedelta(days=atraso - 3), d + pd.Timedelta(days=atraso + 3)))
    return j


fr = []
for jogo in ["mega-sena", "quina", "lotofacil"]:
    k, N = JOGOS[jogo]
    d = carregar(jogo).sort_values("concurso").reset_index(drop=True)
    rep = [np.nan] + [len(set(a) & set(b)) for a, b in zip(d.nums[1:], d.nums[:-1])]
    mu = k * k / N
    var = k * (k / N) * ((N - k) / N) * ((N - k) / (N - 1))
    d = d.assign(zrep=(np.array(rep) - mu) / np.sqrt(var), z2=z_soma(d, jogo) ** 2, jogo=jogo)
    if jogo == "mega-sena":
        d = d[d.concurso != 309]
    d = d[(d.data >= lo) & (d.data <= hi)].dropna(subset=["zrep"])
    fr.append(d[["jogo", "concurso", "data", "zrep", "z2"]])
BASE = pd.concat(fr)


def rodar(atraso, seed):
  D = BASE.copy()
  janela = montar_janela(atraso)
  D["janela"] = D.data.isin(list(janela))

  datas = pd.DatetimeIndex(sorted(D.data.unique()))
  naj = datas.isin(list(janela))
  g = D.groupby("data")
  soma_rep = g.zrep.sum().reindex(datas).values
  soma_z2 = g.z2.sum().reindex(datas).values
  cnt = g.size().reindex(datas).values
  rng = np.random.default_rng(seed)
  k = naj.sum()
  obs_rep = soma_rep[naj].sum() / cnt[naj].sum()
  obs_z2 = soma_z2[naj].sum() / cnt[naj].sum()
  sim_rep = np.empty(100000); sim_z2 = np.empty(100000)
  for i in range(100000):
      idx = rng.choice(len(datas), k, replace=False)
      c = cnt[idx].sum()
      sim_rep[i] = soma_rep[idx].sum() / c; sim_z2[i] = soma_z2[idx].sum() / c

  linhas = [f"Sorteios no período: {len(D)}; na janela de {atraso-3} a {atraso+3} dias: {D.janela.sum()} ({k} datas de {len(datas)})",
            f"Primária: repetição padronizada média na janela {obs_rep:+.3f}, fora {D.zrep[~D.janela].mean():+.3f}; p unilateral = {np.mean(sim_rep >= obs_rep):.3f}",
            f"Secundária: z² médio na janela {obs_z2:.3f}, fora {D.z2[~D.janela].mean():.3f}; p unilateral = {np.mean(sim_z2 >= obs_z2):.3f}"]
  for j in ["mega-sena", "quina", "lotofacil"]:
      s = D[D.jogo == j]
      linhas.append(f"  {j}: {s.janela.sum()} sorteios na janela, repetição padronizada {s.zrep[s.janela].mean():+.3f} contra {s.zrep[~s.janela].mean():+.3f}")
  return linhas


saida = [f"===== Atraso de 50 dias (janela 47 a 53) ====="] + rodar(50, 8)
saida += ["", f"===== Atraso de 21 dias (janela 18 a 24) ====="] + rodar(21, 21)
saida += ["", "Dois atrasos testados: critério corrigido p < 0,005 em cada um."]
salvar("estudo8_atraso_50_dias.txt", "\n".join(saida))
