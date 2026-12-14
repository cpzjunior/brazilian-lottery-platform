"""Estudo 7: frequência recente com decaimento (heurística do repositório).

Peso de cada número no concurso t: soma das aparições anteriores, cada uma
multiplicada por 0,5^(idade/300), idade = concursos entre a aparição e t-1.
Primária: percentil médio dos 6 números sorteados em t entre os 60 (0,5 ao acaso),
unilateral, concursos 301 a 3091, p < 0,01.
Secundária: acertos dos 6 sorteados entre os 6 de maior peso (0,6 por concurso ao acaso).
"""
import numpy as np
from scipy import stats
from scipy.stats import rankdata
from common import carregar, salvar

MEIA_VIDA = 300
m = carregar("mega-sena").sort_values("concurso")
draws = [np.array(n) - 1 for n in m.nums]
conc = m.concurso.values
decai = 0.5 ** (1 / MEIA_VIDA)

W = np.zeros(60)
perc, top, rot = [], [], []
for i, d in enumerate(draws):
    if conc[i] >= 301:
        pct = (rankdata(W) - 0.5) / 60        # percentil de cada número (empates com posto médio)
        perc.append(pct[d].mean())
        top6 = np.argsort(-W, kind="stable")[:6]
        top.append(len(set(top6) & set(d)))
        rot.append(conc[i])
    W *= decai
    W[d] += 1

perc = np.array(perc); top = np.array(top); rot = np.array(rot); T = len(perc)
var1 = (60 ** 2 - 1) / (12 * 60 ** 2)
sd = np.sqrt(var1 / 6 * 54 / 59 / T)
z = (perc.mean() - 0.5) / sd
z_top = (top.sum() - 0.6 * T) / np.sqrt(T * 6 * 0.1 * 0.9 * 54 / 59)
linhas = [f"Concursos testados: {T} (301 a {rot.max()})",
          f"Primária: percentil médio dos sorteados {perc.mean():.4f} (0,5 ao acaso); z = {z:+.2f}; p unilateral = {1-stats.norm.cdf(z):.3f}",
          f"Secundária: acertos entre os 6 de maior peso {top.sum()} (esperado {0.6*T:.0f}); z = {z_top:+.2f}"]
for rotulo, a in [("desde 2009 (1036-)", 1036), ("desde 2019 (2111-)", 2111)]:
    s = rot >= a; Ts = s.sum()
    zs = (perc[s].mean() - 0.5) / np.sqrt(var1 / 6 * 54 / 59 / Ts)
    linhas.append(f"Exploratório, {rotulo}: {Ts} concursos, percentil médio {perc[s].mean():.4f}, z = {zs:+.2f}")
salvar("estudo7_decaimento_recente.txt", "\n".join(linhas))


# ---------- Diagnóstico (exploratório, feito depois do resultado primário) ----------
from scipy.stats import pearsonr


def z_meia_vida(seq, hl, inicio=301):
    W = np.zeros(60); dec = 0.5 ** (1 / hl) if hl else 1.0; P = []
    for i, d in enumerate(seq):
        if i >= inicio - 1:
            P.append(((rankdata(W) - 0.5) / 60)[d].mean())
        W *= dec; W[d] += 1
    P = np.array(P)
    return (P.mean() - 0.5) / np.sqrt(var1 / 6 * 54 / 59 / len(P))


diag = ["Diagnóstico (exploratório):"]
diag.append("  z por meia-vida: " + ", ".join(
    f"{hl if hl else 'sem decaimento'}: {z_meia_vida(draws, hl):+.2f}" for hl in [25, 100, 300, 1000, None]))
diag.append(f"  tempo invertido (pesos vindos de sorteios futuros), meia-vida 300: z = {z_meia_vida(draws[::-1], 300):+.2f}")
F = {}
for nome, a, b in [("1-1035", 1, 1035), ("1036-2110", 1036, 2110), ("2111-3091", 2111, 10**9)]:
    sel = (conc >= a) & (conc <= b)
    F[nome] = np.bincount(np.concatenate([draws[i] for i in np.where(sel)[0]]), minlength=60) / sel.sum()
for a, b in [("1-1035", "1036-2110"), ("1-1035", "2111-3091"), ("1036-2110", "2111-3091")]:
    r, p = pearsonr(F[a], F[b])
    diag.append(f"  correlação das frequências dos 60 números, {a} x {b}: r = {r:+.3f} (p = {p:.3f})")
salvar("estudo7_decaimento_recente.txt", "\n".join(linhas + [""] + diag))
