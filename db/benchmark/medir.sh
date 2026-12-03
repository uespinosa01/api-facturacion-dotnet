#!/usr/bin/env bash
# Mide el reporte lento y el optimizado sobre el SQL Server de docker-compose.
# Uso: docker compose up -d && ./db/benchmark/medir.sh
set -euo pipefail

cd "$(dirname "$0")"
CONTENEDOR=$(docker compose -f ../../docker-compose.yml ps -q sql)
CLAVE="${SA_PASSWORD:-Cambiar_esta_clave_123}"

sql() {
  docker exec -i "$CONTENEDOR" /opt/mssql-tools18/bin/sqlcmd \
    -S localhost -U sa -P "$CLAVE" -C -I -d Facturacion -b "$@"
}

# Ejecuta una consulta 5 veces con caché caliente y devuelve la mediana de CPU, tiempo y lecturas lógicas.
medir() {
  local archivo=$1 etiqueta=$2
  {
    echo "SET STATISTICS IO, TIME ON;"
    for _ in 1 2 3 4 5; do cat "$archivo"; echo "GO"; done
  } | sql -o /dev/stdout 2>&1 | awk -v etiqueta="$etiqueta" '
      /Table .Facturas.*logical reads/ { match($0, /logical reads [0-9]+/); lecturas = substr($0, RSTART + 14, RLENGTH - 14); ejecuto = 1 }
      # Solo el tiempo de ejecución que sigue a la consulta, no el de compilación.
      /CPU time = .*elapsed time/ && ejecuto {
        ejecuto = 0
        match($0, /CPU time = [0-9]+/); cpu[++n] = substr($0, RSTART + 11, RLENGTH - 11) + 0
        match($0, /elapsed time = [0-9]+/); tiempo[n] = substr($0, RSTART + 15, RLENGTH - 15) + 0
      }
      function ordenar(a, k,   i, j, t) {
        for (i = 2; i <= k; i++) { t = a[i]; for (j = i - 1; j >= 1 && a[j] > t; j--) a[j + 1] = a[j]; a[j + 1] = t }
      }
      END {
        ordenar(cpu, n); ordenar(tiempo, n); m = int((n + 1) / 2)
        printf "| %s | %s ms | %s ms | %s |\n", etiqueta, tiempo[m], cpu[m], lecturas
      }'
}

echo "Cargando datos masivos (una sola vez)..."
sql < 01-datos-masivos.sql > /dev/null

sql -Q "IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Facturas_Estado_Fecha') DROP INDEX IX_Facturas_Estado_Fecha ON dbo.Facturas;" > /dev/null

echo
echo "| Variante | Tiempo (mediana) | CPU (mediana) | Lecturas lógicas en Facturas |"
echo "|---|---|---|---|"
medir 02-reporte-lento.sql      "1. Consulta original, sin índice"
sql < 03-indice.sql > /dev/null
medir 02-reporte-lento.sql      "2. Consulta original, con índice"
medir 04-reporte-optimizado.sql "3. Consulta optimizada, con índice"

echo
echo "Comprobación: ambas versiones devuelven los mismos totales."
sql -h -1 -W -Q "SET NOCOUNT ON;
  SELECT 'original', COUNT(*), SUM(Total) FROM (SELECT f.ClienteId, LEFT(CONVERT(char(8), f.Fecha, 112), 6) p, SUM(f.Total) Total
    FROM dbo.Facturas f WHERE CONVERT(char(8), f.Fecha, 112) BETWEEN '20260101' AND '20260331' AND f.Estado = 1
    GROUP BY f.ClienteId, LEFT(CONVERT(char(8), f.Fecha, 112), 6)) x;
  SELECT 'optimizada', COUNT(*), SUM(Total) FROM (SELECT f.ClienteId, DATEFROMPARTS(YEAR(f.Fecha), MONTH(f.Fecha), 1) m, SUM(f.Total) Total
    FROM dbo.Facturas f WHERE f.Estado = 1 AND f.Fecha >= '2026-01-01' AND f.Fecha < '2026-04-01'
    GROUP BY f.ClienteId, DATEFROMPARTS(YEAR(f.Fecha), MONTH(f.Fecha), 1)) x;"
