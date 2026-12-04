using System.Collections.Generic;

CREATE TABLE IF NOT EXISTS grafo_20 (origen text, destino text);

INSERT INTO grafo_20 VALUES
('A', 'B'),
('B', 'C'),
('C', 'A'),
('B', 'D'),
('D', 'E'),
('E', 'F'),
('F', 'D')
ON CONFLICT DO NOTHING;

--Rutas con CYCLE: la cláusula CYCLE vigila la columna actual.
-- Cuando un nodo se repite, marca la fila como ciclo y detiene
-- esa rama, así la consulta nunca entra en un bucle infinito.
-- Las rutas seguras son las que quedan con es_ciclo = false.
WITH RECURSIVE rutas (inicio, actual, nivel) AS (
    SELECT origen, destino, 1
    FROM grafo_20
    UNION ALL
    SELECT r.inicio, g.destino, r.nivel + 1
    FROM rutas AS r
    INNER JOIN grafo_20 AS g
        ON g.origen = r.actual
)
CYCLE actual SET es_ciclo USING camino
SELECT DISTINCT
    inicio,
    actual,
    nivel,
    es_ciclo,
    camino
FROM rutas
WHERE es_ciclo = false
ORDER BY inicio, nivel, actual;