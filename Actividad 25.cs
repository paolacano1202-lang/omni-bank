//Aprendí que pedir un dato puede ser rápido o lento según si existe un camino preparado para encontrarlo. Sin ese camino toca revisar todo, uno por uno. Con un buen atajo, se llega directo a lo que se busca y el tiempo cambia mucho, sobre todo cuando hay muchísima información.


SELECT transaction_id, amount, tx_type, tx_timestamp FROM core.transactions
WHERE account_id='aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'
  AND tx_timestamp>=TIMESTAMPTZ '2026-09-01 00:00+00'
ORDER BY tx_timestamp DESC;
SELECT account_number FROM core.accounts
WHERE customer_id='11111111-1111-1111-1111-111111111111' AND is_active;
EXPLAIN(ANALYZE, BUFFERS)
SELECT transaction_id, amount, tx_type, tx_timestamp FROM core.transactions
WHERE account_id='aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'
  AND tx_timestamp>=TIMESTAMPTZ '2026-09-01 00:00+00'
ORDER BY tx_timestamp DESC;
EXPLAIN(ANALYZE, BUFFERS)
SELECT account_number FROM core.accounts
WHERE customer_id='11111111-1111-1111-1111-111111111111' AND is_active;
CREATE INDEX IF NOT EXISTS idx_tx_account_time
ON core.transactions(account_id, tx_timestamp DESC) INCLUDE (amount, tx_type);
CREATE INDEX IF NOT EXISTS idx_accounts_active_customer
ON core.accounts(customer_id) WHERE is_active;
ANALYZE core.transactions;
ANALYZE core.accounts;
EXPLAIN(ANALYZE, BUFFERS)
SELECT transaction_id, amount, tx_type, tx_timestamp FROM core.transactions
WHERE account_id='aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'
  AND tx_timestamp>=TIMESTAMPTZ '2026-09-01 00:00+00'
ORDER BY tx_timestamp DESC;
EXPLAIN(ANALYZE, BUFFERS)
SELECT account_number FROM core.accounts
WHERE customer_id='11111111-1111-1111-1111-111111111111' AND is_active;