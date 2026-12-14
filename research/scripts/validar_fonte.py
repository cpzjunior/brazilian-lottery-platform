"""Confere a Mega-Sena do LotoGestão contra o banco local do projeto, se existir."""
import json
import sqlite3
from common import ROOT, carregar, salvar

db = ROOT.parent / "src" / "BrazilianLotteryPlatform" / "Infrastructure" / "Data" / "brazilian-lottery.db"
m = carregar("mega-sena")
if not db.exists():
    salvar("validar_fonte.txt", f"Banco local não encontrado em {db}; validação pulada.")
else:
    c = sqlite3.connect(db)
    ref = {r[0]: json.loads(r[1]) for r in c.execute(
        "select Draw, Numbers from LotteryHistories where LotteryConfigId='mega-sena'")}
    comuns = [k for k in m.concurso if k in ref]
    dif = [k for k, n in zip(m.concurso, m.nums) if k in ref and sorted(n) != sorted(ref[k])]
    salvar("validar_fonte.txt",
           f"LotoGestão: {len(m)} concursos; no banco local: {len(ref)}; em comum: {len(comuns)}; divergentes: {len(dif)}")
