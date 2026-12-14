"""Estudo 3: Mega da Virada (18 edições, 2008 a 2025).

Primária: média de z² da soma padronizada maior que a de sorteios comuns
(100 mil sorteios aleatórios de 18 concursos comuns; p < 0,01).
Secundária: proporção de números de 1 a 31 acima de 31/60.
"""
import numpy as np
from scipy import stats
from common import carregar, z_soma, salvar

VIRADA = [1035, 1140, 1245, 1350, 1455, 1560, 1665, 1775, 1890, 2000,
          2110, 2220, 2330, 2440, 2550, 2670, 2810, 2955]
m = carregar("mega-sena")
z = z_soma(m, "mega-sena").values
isv = m.concurso.isin(VIRADA).values
assert isv.sum() == 18
obs = np.mean(z[isv] ** 2)
rng = np.random.default_rng(1)
pool = z[~isv] ** 2
sims = np.array([rng.choice(pool, 18, replace=False).mean() for _ in range(100000)])
nums = np.array(m.nums.tolist())[isv]
k = int((nums <= 31).sum()); n = 108
mu = n * 31 / 60; sd = np.sqrt(18 * 6 * (31 / 60) * (29 / 60) * (54 / 59))
salvar("estudo3_virada.txt",
       f"Média de z² na Virada: {obs:.3f} (esperado 1); p = {np.mean(sims >= obs):.3f}\n"
       f"Números de 1 a 31: {k} de {n}; esperado {mu:.1f}; z = {(k-mu)/sd:+.2f}; "
       f"p unilateral = {1-stats.norm.cdf((k-mu)/sd):.3f}")
