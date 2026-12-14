"""Teste principal de ξ: correlação entre loterias sorteadas na mesma noite.

Mega-Sena a partir do concurso 1036 (procedimento atual). Estatística: z da
soma padronizada; Pearson por par; p unilateral por 100 mil permutações;
correção de Holm. Equivalência: IC 95% dentro de (-0,05; 0,05).
"""
import numpy as np
import pandas as pd
from common import carregar, z_soma, salvar

src = {}
for jogo in ["mega-sena", "quina", "lotofacil"]:
    d = carregar(jogo)
    if jogo == "mega-sena":
        d = d[d.concurso >= 1036]
    src[jogo] = d.assign(z=z_soma(d, jogo)).groupby("data").z.mean()

rng = np.random.default_rng(42)
res = []
for a, b in [("mega-sena", "quina"), ("mega-sena", "lotofacil"), ("quina", "lotofacil")]:
    j = pd.concat([src[a], src[b]], axis=1, join="inner").dropna()
    x, y = j.iloc[:, 0].values, j.iloc[:, 1].values
    r = np.corrcoef(x, y)[0, 1]; n = len(x)
    perm = np.array([np.corrcoef(x, rng.permutation(y))[0, 1] for _ in range(100000)])
    p = np.mean(perm >= r)
    se = 1 / np.sqrt(n - 3)
    lo, hi = np.tanh([np.arctanh(r) - 1.96 * se, np.arctanh(r) + 1.96 * se])
    res.append([f"{a} x {b}", n, j.index.min().date(), j.index.max().date(), r, lo, hi, p])

ps = np.array([r[-1] for r in res]); order = np.argsort(ps); holm = np.empty(3); run = 0
for i, idx in enumerate(order):
    run = max(run, (3 - i) * ps[idx]); holm[idx] = min(1, run)
linhas = ["par | noites | período | r | IC 95% | p unilateral | p Holm | equivalência"]
for r, h in zip(res, holm):
    eq = "sim" if (r[5] > -0.05 and r[6] < 0.05) else "não"
    linhas.append(f"{r[0]} | {r[1]} | {r[2]} a {r[3]} | {r[4]:+.4f} | {r[5]:+.3f} a {r[6]:+.3f} | {r[7]:.3f} | {h:.3f} | {eq}")
salvar("estudo4_correlacao_loterias.txt", "\n".join(linhas))
