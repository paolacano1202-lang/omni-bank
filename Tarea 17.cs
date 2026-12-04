SELECT
    account_id,
    transaction_id,
    tx_timestamp,
    amount,
    SUM(amount) OVER (
        PARTITION BY account_id
        ORDER BY tx_timestamp, transaction_id
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS acumulado_rows,
    SUM(amount) OVER (
        PARTITION BY account_id
        ORDER BY tx_timestamp
        RANGE BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS acumulado_range
FROM core.transactions
ORDER BY account_id, tx_timestamp, transaction_id;
--En los seis eventos reales no hay fechas empatadas dentro de
-- una misma cuenta, por eso ambos acumulados coinciden allí.

-- PRUEBA DIAGNÓSTICA (no es parte del proyecto, no se inserta
-- nada en core): tres valores 10, 20 y 30, con los dos primeros
-- en la misma fecha.
WITH muestra (id, tx_timestamp, amount) AS (
    VALUES
        (1, TIMESTAMP '2026-01-01 10:00:00', 10),
        (2, TIMESTAMP '2026-01-01 10:00:00', 20),
        (3, TIMESTAMP '2026-01-02 10:00:00', 30)
)
SELECT
    id,
    tx_timestamp,
    amount,
    SUM(amount) OVER (
        ORDER BY tx_timestamp, id
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS acumulado_rows,
    SUM(amount) OVER (
        ORDER BY tx_timestamp
        RANGE BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS acumulado_range
FROM muestra
ORDER BY id;
--Resultado de la prueba:
--ROWS:  10, 30, 60.Cada fila suma solo hasta su propia posición.
-- RANGE: 30, 30, 60.Las dos primeras filas comparten fecha, así
-- que se tratan como compañeras y ambas muestran ya la suma de
-- las dos: 10 + 20 = 30.Por eso difieren en las filas empatadas
-- y vuelven a coincidir en la última, donde ya se sumó todo.