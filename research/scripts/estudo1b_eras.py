"""Estudo 1b (exploratório): suavidade por final e por dezena em cada era de equipamento.

Marcos aproximados pelo primeiro concurso de cada ano de troca:
2009 (1036), 2014 (1561), 2019 (2111). Oito testes no total.
"""
import numpy as np
from common import carregar, p_suavidade, salvar

m = carregar("mega-sena")
nums_all = np.array(m.nums.tolist())
eras = [("antes de 2009", 1, 1035), ("2009-2013", 1036, 1560),
        ("2014-2018", 1561, 2110), ("2019-hoje", 2111, 10**9)]
linhas = ["era | concursos | p finais | p dezenas"]
for nome, a, b in eras:
    sel = (m.concurso >= a) & (m.concurso <= b)
    nums = nums_all[sel.values]; n = len(nums)
    fin = nums % 10
    C = np.array([(fin == (k % 10)).sum() for k in range(1, 11)])
    zf = (C - n * 0.6) / np.sqrt(n * 6 * 0.1 * 0.9 * 54 / 59)
    dec = (nums - 1) // 10
    D = np.array([(dec == k).sum() for k in range(6)])
    zd = (D - n) / np.sqrt(n * 6 * (1 / 6) * (5 / 6) * 54 / 59)
    linhas.append(f"{nome} | {n} | {p_suavidade(zf):.2f} | {p_suavidade(zd):.2f}   (z dezenas: {np.round(zd,1).tolist()})")
salvar("estudo1b_eras.txt", "\n".join(linhas))
