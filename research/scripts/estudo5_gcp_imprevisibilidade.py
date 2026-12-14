"""Estudo 5: GCP 1, eventos agendados versus imprevisíveis.

Classificação feita às cegas, só pelo nome (data/gcp/gcp1_classificacao.csv),
antes de ver os z. Teste: z médio imprevisível - agendado, unilateral,
100 mil permutações dos rótulos, p < 0,01. Ambíguos ficam de fora.
"""
import numpy as np
import pandas as pd
from common import DATA, salvar

ev = pd.read_csv(DATA / "gcp" / "gcp1_eventos.csv", dtype={"evento": str})
cl = pd.read_csv(DATA / "gcp" / "gcp1_classificacao.csv", dtype={"evento": str})
d = ev.merge(cl, on="evento")
assert len(d) == 500
z = d.z.values
linhas = [f"Todos: {len(z)} eventos, z médio {z.mean():.3f}, Stouffer {z.sum()/np.sqrt(len(z)):.2f} (oficial: 7,31)"]
for c in ["agendado", "imprevisivel", "ambiguo"]:
    zz = d[d.classe == c].z.values
    linhas.append(f"{c}: {len(zz)} eventos, z médio {zz.mean():.3f}, Stouffer {zz.sum()/np.sqrt(len(zz)):.2f}")
s = d[d.classe != "ambiguo"]; zz = s.z.values; imp = (s.classe == "imprevisivel").values
obs = zz[imp].mean() - zz[~imp].mean()
rng = np.random.default_rng(7); nU = imp.sum(); sims = np.empty(100000)
for i in range(100000):
    p = rng.permutation(len(zz)); sims[i] = zz[p[:nU]].mean() - zz[p[nU:]].mean()
linhas.append(f"Diferença imprevisível - agendado: {obs:+.3f}; p unilateral {np.mean(sims >= obs):.3f}")
salvar("estudo5_gcp_imprevisibilidade.txt", "\n".join(linhas))
