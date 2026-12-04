using System.Security.Cryptography;

SELECT
    ac.account_id,
    ultimo.new_balance AS saldo_segun_ledger,
    ac.balance AS saldo_en_cuentas,
    ac.balance - ultimo.new_balance AS diferencia
FROM core.accounts AS ac
LEFT JOIN (
    SELECT DISTINCT ON (account_id)
        account_id,
        new_balance
    FROM ledger_balance_audit
    ORDER BY account_id, created_at DESC, event_id DESC
) AS ultimo
    ON ultimo.account_id = ac.account_id
ORDER BY ac.account_id;

--Totales por cuenta desde el ledger: movimientos, volumen
-- bruto y flujo neto, para compararlos con el resumen de la
-- actividad.
SELECT
    account_id,
    COUNT(*) AS total_movimientos,
    SUM(ABS(amount)) AS volumen_bruto,
    SUM(amount) AS flujo_neto
FROM ledger_balance_audit
GROUP BY account_id
ORDER BY account_id;

--Guardia del ledger: ningún registro puede decir que el nuevo
-- balance es distinto de sumar el importe al balance anterior.
-- Un registro imposible, así, la propia base de datos lo rechaza.
ALTER TABLE ledger_balance_audit
    DROP CONSTRAINT IF EXISTS chk_ledger_coherente;
ALTER TABLE ledger_balance_audit
    ADD CONSTRAINT chk_ledger_coherente
    CHECK (new_balance = previous_balance + amount);
