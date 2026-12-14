"""Estudo 1: mistura incompleta no globo da Mega-Sena.

Hipótese: a posição inicial nos dez canos (agrupados pelo final) deixa uma
assinatura nas frequências dos finais. Numerando os canos
de 1 a 10, o coletor fica entre os canos 5 e 6. Critério registrado: p < 0,01 no teste
de suavidade (ordem física dos canos contra todas as 10! ordens).
"""
import numpy as np
from scipy import stats
from common import carregar, p_suavidade, salvar

m = carregar("mega-sena")
linhas = []


def bloco(df, rotulo, n_bolas_por_sorteio=6):
    fin = np.array(df.nums.tolist()) % 10
    n = len(df)
    C = np.array([(fin == (k % 10)).sum() for k in range(1, 11)])  # canos 1..10 (cano 10 = final 0)
    E = n * n_bolas_por_sorteio / 10
    z = (C - E) / np.sqrt(n * 6 * 0.1 * 0.9 * 54 / 59)
    sd = np.sqrt(n * 6 * 0.2 * 0.8 * 54 / 59)
    o34 = C[2] + C[3]; z34 = (o34 - n * 6 * 0.2) / sd
    o56 = C[4] + C[5]; z56 = (o56 - n * 6 * 0.2) / sd
    return n, C, z, p_suavidade(z), stats.chisquare(C).pvalue, o34, z34, o56, z56


n, C, z, p, pchi, o34, z34, o56, z56 = bloco(m, "todos")
linhas.append(f"Concursos: {n} ({n*6} bolas). Esperado por final: {n*6/10:.1f}")
linhas.append("Contagem por cano (final): " + ", ".join(f"{k+1}({(k+1)%10}): {c}" for k, c in enumerate(C)))
linhas.append(f"p suavidade (primário) = {p:.3f}; qui-quadrado uniformidade p = {pchi:.3f}")
linhas.append(f"Finais 5 e 6 (canos sobre o coletor): {o56} contra {n*6*0.2:.0f} esperados (z = {z56:+.2f})")
linhas.append(f"Finais 3 e 4: {o34} contra {n*6*0.2:.0f} esperados (z = {z34:+.2f})")

linhas.append("\nPor período (exploratório):")
for rot, a, b in [("antes de 2009 (1-1035)", 1, 1035), ("desde 2009 (1036-)", 1036, 10**9)]:
    s = m[(m.concurso >= a) & (m.concurso <= b)]
    n, C, z, p, pchi, o34, z34, o56, z56 = bloco(s, rot)
    linhas.append(f"  {rot}: concursos {n}, p suavidade {p:.3f}, z finais 5 e 6 {z56:+.2f}, z finais 3 e 4 {z34:+.2f}")

linhas.append("\nPor posição de extração, desde 2009 (previsão 3, decaimento):")
s = m[m.concurso >= 1036]
O = np.array(s.ordem.tolist())
for pos in range(6):
    f = O[:, pos] % 10; n = len(O)
    C = np.array([(f == (k % 10)).sum() for k in range(1, 11)])
    zz = (C - n / 10) / np.sqrt(n * 0.1 * 0.9)
    z34 = (C[2] + C[3] - n * 0.2) / np.sqrt(n * 0.16)
    z56 = (C[4] + C[5] - n * 0.2) / np.sqrt(n * 0.16)
    linhas.append(f"  bola {pos+1}: p suavidade {p_suavidade(zz):.3f}, qui-quadrado p {stats.chisquare(C).pvalue:.3f}, z finais 5 e 6 {z56:+.2f}, z finais 3 e 4 {z34:+.2f}")

salvar("estudo1_mistura.txt", "\n".join(linhas))
