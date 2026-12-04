using Microsoft.Win32;
using System.Collections.Concurrent;

CREATE TABLE IF NOT EXISTS ledger_balance_audit (
    event_id integer PRIMARY KEY,
    account_id text NOT NULL,
    amount numeric(15,2) NOT NULL,
    previous_balance numeric(15,2) NOT NULL,
    new_balance numeric(15,2) NOT NULL,
    created_at timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CHECK (new_balance = previous_balance + amount)
);

--Registro de los movimientos: el balance anterior de cada
-- evento es lo que se había acumulado hasta el evento anterior
-- de la misma cuenta, y el nuevo balance es ese acumulado ya
-- con el importe del evento aplicado.
INSERT INTO ledger_balance_audit
    (event_id, account_id, amount, previous_balance, new_balance, created_at)
SELECT
    transaction_id,
    account_id,
    amount,
    COALESCE(
        SUM(amount) OVER(
            PARTITION BY account_id
            ORDER BY created_at, transaction_id
            ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING
        ), 0),
    SUM(amount) OVER (
        PARTITION BY account_id
        ORDER BY created_at, transaction_id
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ),
    created_at
FROM core.transactions
ON CONFLICT (event_id) DO NOTHING;

--Historial reconstruido de una cuenta, en orden de created_at.
SELECT event_id, account_id, amount, previous_balance, new_balance, created_at
FROM ledger_balance_audit
WHERE account_id = 'ACCT-1001'
ORDER BY created_at, event_id;

--Resumen por cliente: número de eventos, volumen bruto (suma
-- de importes sin signo) y flujo registrado (suma con signo).
-- Quien no tiene cuenta ni movimientos no aparece en el resumen.
SELECT
    c.customer_id,
    COUNT(a.event_id) AS eventos,
    SUM(ABS(a.amount)) AS volumen_bruto,
    SUM(a.amount) AS flujo_registrado
FROM ledger_balance_audit AS a
INNER JOIN core.accounts AS ac
    ON ac.account_id = a.account_id
INNER JOIN core.customers AS c
    ON c.customer_id = ac.customer_id
GROUP BY c.customer_id
ORDER BY c.customer_id;