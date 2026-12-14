"""Roda todos os estudos em sequência e grava os resultados em results/."""
import runpy
from pathlib import Path

AQUI = Path(__file__).resolve().parent
for nome in ["validar_fonte", "estudo1_mistura", "estudo1b_eras", "estudo2_intencao",
             "estudo3_virada", "estudo4_correlacao_loterias",
             "estudo5_gcp_imprevisibilidade", "estudo6_loterias_datas_gcp",
             "estudo7_decaimento_recente", "estudo8_atraso_50_dias"]:
    print(f"\n===== {nome} =====")
    runpy.run_path(str(AQUI / f"{nome}.py"), run_name="__main__")
