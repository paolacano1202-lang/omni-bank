WITH RECURSIVE rutas (inicio, actual, nivel, ruta) AS (
    SELECT
        origen,
        destino,
        1,
        origen || ' -> ' || destino
    FROM grafo_20
    UNION ALL
    SELECT
        r.inicio,
        g.destino,
        r.nivel + 1,
        r.ruta || ' -> ' || g.destino
    FROM rutas AS r
    INNER JOIN grafo_20 AS g
        ON g.origen = r.actual
)
CYCLE actual SET es_ciclo USING camino
SELECT DISTINCT
    inicio,
    ruta,
    nivel,
    actual AS nodo_final
FROM rutas
WHERE es_ciclo = false
  AND inicio IN ('A', 'B', 'C')
ORDER BY inicio, nivel, ruta;