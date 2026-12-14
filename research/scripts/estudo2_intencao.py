"""Estudo 2: intenção coletiva dos apostadores.

Previsão registrada: a proporção de números de 1 a 31 supera 31/60
(teste unilateral, p < 0,01).
"""
import numpy as np
from scipy import stats
from common import carregar, salvar

m = carregar("mega-sena")
nums = np.array(m.nums.tolist()); n = len(nums)
k = int((nums <= 31).sum())
mu = n * 6 * 31 / 60
sd = np.sqrt(n * 6 * (31 / 60) * (29 / 60) * (54 / 59))
z = (k - mu) / sd
salvar("estudo2_intencao.txt",
       f"Concursos: {n}. Números de 1 a 31: {k} de {n*6} ({k/(n*6):.4f}); esperado {mu:.0f} ({31/60:.4f})\n"
       f"z = {z:+.2f}; p unilateral = {1-stats.norm.cdf(z):.3f}")
