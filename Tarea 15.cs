/*
 En esta actividad aprendí que un movimiento no se entiende igual si lo veo solo que si lo comparo con lo que normalmente pasa en su cuenta. También vi que no es lo mismo compararlo con su propia cuenta que con todas las cuentas que usan la misma moneda, porque cada comparación cuenta una historia distinta. Y me quedó claro que llevar la cuenta de cuánto se va juntando, paso a paso, ayuda a ver cómo va creciendo el total sin perder de vista ningún movimiento.


SELECT t.transaction_id, a.account_number, a.currency, t.amount,
       ROUND(AVG(t.amount) OVER (PARTITION BY t.account_id),2) AS account_average,
       ROUND(AVG(t.amount) OVER (PARTITION BY a.currency),2) AS currency_average,
       SUM(t.amount) OVER (PARTITION BY t.account_id ORDER BY t.tx_timestamp,t.transaction_id
         ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS cumulative_gross_volume,
       ROUND(t.amount - AVG(t.amount) OVER (PARTITION BY t.account_id),2) AS account_gap
FROM core.transactions t JOIN core.accounts a USING (account_id)
ORDER BY a.account_number, t.tx_timestamp, t.transaction_id;
SELECT account_id,ROUND(AVG(amount),2) AS account_average
FROM core.transactions WHERE account_id='aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa'
GROUP BY account_id;
SELECT a.currency,ROUND(AVG(t.amount),2) AS currency_average
FROM core.transactions t JOIN core.accounts a USING (account_id)
WHERE a.currency='USD' GROUP BY a.currency;
 * 