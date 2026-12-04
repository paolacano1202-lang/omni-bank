EXPLAIN ANALYZE
SELECT customer_id, COUNT(*) AS eventos
FROM core.transactions
WHERE created_at >= DATE '2026-01-01'
  AND created_at <  DATE '2026-02-01'
GROUP BY customer_id;

--Índice compuesto: primero ordena por cliente y, dentro de cada
-- cliente, por fecha. Sirve justo para consultas que buscan un
-- cliente en un periodo.
CREATE INDEX IF NOT EXISTS idx_transactions_customer_created
    ON core.transactions USING btree (customer_id, created_at);

--Plan con el índice compuesto:
EXPLAIN ANALYZE
SELECT customer_id, COUNT(*) AS eventos
FROM core.transactions
WHERE created_at >= DATE '2026-01-01'
  AND created_at <  DATE '2026-02-01'
GROUP BY customer_id;
