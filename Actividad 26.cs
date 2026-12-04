using System.Collections.Generic;

ALTER TABLE core.accounts
    ADD COLUMN IF NOT EXISTS tags text[] NOT NULL DEFAULT '{}';

-- GIN: para arreglos. Permite buscar cuentas que contengan una
-- etiqueta sin revisar arreglo por arreglo.
CREATE INDEX IF NOT EXISTS idx_accounts_tags_gin
    ON core.accounts USING gin (tags);

-- BRIN: para datos que ya vienen ordenados en disco, como las
-- fechas de los movimientos. Guarda solo rangos por bloque, por
-- eso es muy ligero y acelera las consultas por periodos.
CREATE INDEX IF NOT EXISTS idx_transactions_created_brin
    ON core.transactions USING brin (created_at);

-- GiST: para datos espaciales y rangos. Aquí se aplica sobre un
-- rango de tiempo de cada movimiento, que es el uso de rangos
-- más cercano a este proyecto; su terreno natural son las
-- ubicaciones y las figuras en un mapa.
CREATE INDEX IF NOT EXISTS idx_transactions_rango_gist
    ON core.transactions
    USING gist ((tstzrange(created_at, created_at + INTERVAL '1 day')));

-- Consulta por etiquetas (usa GIN):
SELECT account_id, tags
FROM core.accounts
WHERE tags @> ARRAY['premium'];

-- Consulta de rango de fechas (la mejora BRIN, porque los
-- movimientos se cargan en orden de fecha y el índice sabe en
-- qué bloques puede estar cada periodo, sin leer los demás):
SELECT account_id, COUNT(*) AS eventos, SUM(amount) AS total
FROM core.transactions
WHERE created_at >= DATE '2026-09-01'
  AND created_at <  DATE '2026-10-01'
GROUP BY account_id
ORDER BY account_id;
ALTER TABLE core.accounts
    ADD COLUMN IF NOT EXISTS tags text[] NOT NULL DEFAULT '{}';

-- GIN: para arreglos. Permite buscar cuentas que contengan una
-- etiqueta sin revisar arreglo por arreglo.
CREATE INDEX IF NOT EXISTS idx_accounts_tags_gin
    ON core.accounts USING gin (tags);

-- BRIN: para datos que ya vienen ordenados en disco, como las
-- fechas de los movimientos. Guarda solo rangos por bloque, por
-- eso es muy ligero y acelera las consultas por periodos.
CREATE INDEX IF NOT EXISTS idx_transactions_created_brin
    ON core.transactions USING brin (created_at);

-- GiST: para datos espaciales y rangos. Aquí se aplica sobre un
-- rango de tiempo de cada movimiento, que es el uso de rangos
-- más cercano a este proyecto; su terreno natural son las
-- ubicaciones y las figuras en un mapa.
CREATE INDEX IF NOT EXISTS idx_transactions_rango_gist
    ON core.transactions
    USING gist ((tstzrange(created_at, created_at + INTERVAL '1 day')));

-- Consulta por etiquetas (usa GIN):
SELECT account_id, tags
FROM core.accounts
WHERE tags @> ARRAY['premium'];

-- Consulta de rango de fechas (la mejora BRIN, porque los
-- movimientos se cargan en orden de fecha y el índice sabe en
-- qué bloques puede estar cada periodo, sin leer los demás):
SELECT account_id, COUNT(*) AS eventos, SUM(amount) AS total
FROM core.transactions
WHERE created_at >= DATE '2026-09-01'
  AND created_at <  DATE '2026-10-01'
GROUP BY account_id
ORDER BY account_id;
