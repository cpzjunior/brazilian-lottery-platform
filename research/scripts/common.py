"""Funções compartilhadas pelos estudos.

Todos os caminhos são relativos à pasta research/, então os scripts
funcionam de qualquer diretório.
"""
from pathlib import Path
import re
import numpy as np
import pandas as pd

ROOT = Path(__file__).resolve().parent.parent
DATA = ROOT / "data"
RESULTS = ROOT / "results"
RESULTS.mkdir(exist_ok=True)

# (k números sorteados, N números possíveis)
JOGOS = {"mega-sena": (6, 60), "quina": (5, 80), "lotofacil": (15, 25)}


def carregar(jogo: str) -> pd.DataFrame:
    """Carrega o histórico do LotoGestão com listas de números."""
    d = pd.read_csv(DATA / "lotogestao" / f"{jogo}.csv",
                    dtype={"dezenas": str, "dezenas_ordem_sorteio": str, "tipo_especial": str})
    d["nums"] = d.dezenas.str.split().apply(lambda x: [int(i) for i in x])
    d["ordem"] = d.dezenas_ordem_sorteio.fillna("").str.split().apply(lambda x: [int(i) for i in x])
    d["data"] = pd.to_datetime(d.data)
    return d


def z_soma(d: pd.DataFrame, jogo: str) -> pd.Series:
    """Soma dos números padronizada: k de 1..N sem reposição."""
    k, N = JOGOS[jogo]
    media = k * (N + 1) / 2
    var = k * (N - k) * (N + 1) / 12
    return (d.nums.apply(sum) - media) / np.sqrt(var)


def suavidade(z: np.ndarray) -> float:
    """Soma dos quadrados das diferenças entre vizinhos (menor = mais suave)."""
    return float(np.sum(np.diff(z, axis=-1) ** 2, axis=-1))


def p_suavidade(z: np.ndarray) -> float:
    """p-valor exato contra todas as permutações da ordem (até 10 elementos)."""
    import itertools
    perms = np.array(list(itertools.permutations(range(len(z)))), dtype=np.int8)
    s = np.sum(np.diff(z[perms], axis=-1) ** 2, axis=-1)
    return float(np.mean(s <= suavidade(z) + 1e-12))


def datas_gcp1() -> set:
    """Todas as datas cobertas pelos 500 eventos formais do GCP 1."""
    ev = pd.read_csv(DATA / "gcp" / "gcp1_eventos.csv", dtype=str)
    out = set()
    for s in ev.data:
        p = re.findall(r"\d{8}", s)
        out.update(pd.date_range(pd.to_datetime(p[0]), pd.to_datetime(p[-1])))
    return out


def salvar(nome: str, texto: str) -> None:
    (RESULTS / nome).write_text(texto.strip() + "\n", encoding="utf-8")
    print(texto)
