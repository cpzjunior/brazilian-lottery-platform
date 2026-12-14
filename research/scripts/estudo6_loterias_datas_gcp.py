"""Estudo 6: loterias nas datas de eventos do GCP 1 e replicação com o GCP 2.0.

Primária: média de z² dos sorteios em datas de evento maior que nas outras
datas do período (100 mil sorteios aleatórios de datas; p < 0,01).
Secundária: correlação entre loterias maior em datas de evento.
Replicação: mesma regra com os 23 eventos do registro do GCP 2.0.
"""
import numpy as np
import pandas as pd
from common import DATA, carregar, z_soma, datas_gcp1, salvar

JOGOS = ["mega-sena", "quina", "lotofacil"]


def montar(lo, hi):
    fr = []
    for jogo in JOGOS:
        d = carregar(jogo); d = d[(d.data >= lo) & (d.data <= hi)]
        fr.append(pd.DataFrame({"jogo": jogo, "data": d.data.values, "z": z_soma(d, jogo).values}))
    return pd.concat(fr)


def teste(D, edates, seed):
    D = D.assign(ev=D.data.isin(list(edates)))
    dates = pd.DatetimeIndex(sorted(D.data.unique()))
    evd = dates.isin(list(edates))
    g = D.groupby("data").z
    z2 = g.apply(lambda s: (s ** 2).sum()).reindex(dates).values
    cnt = g.size().reindex(dates).values
    obs = z2[evd].sum() / cnt[evd].sum(); base = z2[~evd].sum() / cnt[~evd].sum()
    rng = np.random.default_rng(seed); k = evd.sum(); sims = np.empty(100000)
    for i in range(100000):
        idx = rng.choice(len(dates), k, replace=False); sims[i] = z2[idx].sum() / cnt[idx].sum()
    return D, k, obs, base, np.mean(sims >= obs)


linhas = ["GCP 1 (07/08/1998 a 12/12/2015):"]
D, k, obs, base, p = teste(montar(pd.Timestamp("1998-08-07"), pd.Timestamp("2015-12-12")), datas_gcp1(), 3)
linhas.append(f"  sorteios {len(D)}, em datas de evento {D.ev.sum()} ({k} datas)")
linhas.append(f"  z² médio: eventos {obs:.3f}, outras {base:.3f}; p unilateral {p:.3f}")
for j in JOGOS:
    s = D[D.jogo == j]
    linhas.append(f"  {j}: {s.ev.sum()} sorteios em datas de evento, z² {np.mean(s.z[s.ev]**2):.3f} contra {np.mean(s.z[~s.ev]**2):.3f}")
P = D.pivot_table(index="data", columns="jogo", values="z", aggfunc="mean"); ed = list(datas_gcp1())
for a, b in [("mega-sena", "quina"), ("mega-sena", "lotofacil"), ("quina", "lotofacil")]:
    j = P[[a, b]].dropna(); e = j.index.isin(ed)
    re_ = np.corrcoef(j[e][a], j[e][b])[0, 1]; ro = np.corrcoef(j[~e][a], j[~e][b])[0, 1]
    zd = (np.arctanh(re_) - np.arctanh(ro)) / np.sqrt(1 / (e.sum() - 3) + 1 / ((~e).sum() - 3))
    linhas.append(f"  correlação {a} x {b}: {e.sum()} noites de evento, r {re_:+.3f} contra {ro:+.3f} (z da diferença {zd:+.2f})")

g2 = pd.read_csv(DATA / "gcp" / "gcp2_eventos.csv")
win = [(pd.Timestamp(s), pd.Timestamp(s) + pd.Timedelta(hours=h)) for s, h in zip(g2.inicio_utc, g2.duracao_horas)]
ed2 = set()
for a, b in win:  # datas em horário de Brasília (UTC-3)
    ed2.update(pd.date_range((a - pd.Timedelta(hours=3)).normalize(), (b - pd.Timedelta(hours=3)).normalize()))
D2, k2, obs2, base2, p2 = teste(montar(pd.Timestamp("2023-06-28"), pd.Timestamp("2024-10-11")), ed2, 5)
D2["t"] = D2.data + pd.Timedelta(hours=23)  # sorteio por volta de 20h em Brasília
w = D2[D2.t.apply(lambda t: any(a <= t <= b for a, b in win))]
linhas.append("\nGCP 2.0 (replicação, 28/06/2023 a 11/10/2024):")
linhas.append(f"  sorteios {len(D2)}, em datas de evento {D2.ev.sum()} ({k2} datas)")
linhas.append(f"  z² médio: eventos {obs2:.3f}, outras {base2:.3f}; p unilateral {p2:.3f}")
linhas.append(f"  dentro da janela do evento: {len(w)} sorteios, z² médio {np.mean(w.z**2):.3f}")
salvar("estudo6_loterias_datas_gcp.txt", "\n".join(linhas))
