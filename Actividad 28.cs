CREATE OR REPLACE VIEW v_resumen_cliente AS
WITH por_cuenta AS (
    SELECT
        ac.account_id,
        ac.customer_id,
        COUNT(t.transaction_id) AS eventos,
        COALESCE(SUM(ABS(t.amount)), 0) AS volumen_bruto,
        COALESCE(SUM(
            CASE
                WHEN t.tx_type IN('DEPOSIT', 'DEPOSITO') THEN ABS(t.amount)
                WHEN t.tx_type IN('WITHDRAWAL', 'RETIRO', 'TRANSFER') THEN - ABS(t.amount)
                ELSE t.amount
            END
        ), 0) AS flujo_neto
    FROM core.accounts AS ac
    LEFT JOIN core.transactions AS t
        ON t.account_id = ac.account_id
    GROUP BY ac.account_id, ac.customer_id
)
SELECT
    c.customer_id,
    COUNT(pc.account_id) AS num_cuentas,
    COALESCE(SUM(pc.eventos), 0) AS eventos,
    COALESCE(SUM(pc.volumen_bruto), 0) AS volumen_bruto,
    COALESCE(SUM(pc.flujo_neto), 0) AS flujo_registrado
FROM core.customers AS c
LEFT JOIN por_cuenta AS pc
    ON pc.customer_id = c.customer_id
GROUP BY c.customer_id;

SELECT customer_id, num_cuentas, eventos, volumen_bruto, flujo_registrado
FROM v_resumen_cliente
ORDER BY customer_id;
--Con LEFT JOIN, el cliente sin cuentas no desaparece del
-- resumen: aparece con cero cuentas y medidas en cero gracias
-- a COALESCE.

-- Verificación independiente, directo de las tablas fuente:
SELECT COUNT(*) AS total_clientes FROM core.customers;
SELECT COUNT(*) AS total_cuentas FROM core.accounts;
SELECT COUNT(*) AS total_eventos FROM core.transactions;