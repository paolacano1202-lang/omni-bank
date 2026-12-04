EXPLAIN ANALYZE
SELECT account_id, COUNT(*) AS eventos, SUM(amount) AS total
FROM core.transactions
GROUP BY account_id;

EXPLAIN ANALYZE
SELECT customer_id, COUNT(*) AS eventos
FROM core.transactions
GROUP BY customer_id;

--Índices B - tree: ordenan los valores de la columna y permiten
-- llegar directo a las filas de una cuenta o de un cliente, sin
-- recorrer toda la tabla.
CREATE INDEX IF NOT EXISTS idx_transactions_account_id
    ON core.transactions USING btree (account_id);

CREATE INDEX IF NOT EXISTS idx_transactions_customer_id
    ON core.transactions USING btree (customer_id);

--DESPUÉS: las mismas consultas ya con índice.
EXPLAIN ANALYZE
SELECT account_id, COUNT(*) AS eventos, SUM(amount) AS total
FROM core.transactions
GROUP BY account_id;

EXPLAIN ANALYZE
SELECT customer_id, COUNT(*) AS eventos
FROM core.transactions
GROUP BY customer_id;