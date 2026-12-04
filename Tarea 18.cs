/*
 Aprendí que a veces no alcanza con mirar los totales de una sola manera. Cruzar las miradas, por moneda y por tipo de cuenta a la vez, deja ver cosas que por separado se escapan. Y también que no se pueden sumar todos los resultados sin pensar, porque muchos ya se incluyen unos dentro de otros.

SELECT GROUPING(currency,account_type) AS subtotal_level,
       currency, account_type, COUNT(*) AS account_count, SUM(balance) AS balance_total
FROM core.accounts WHERE is_active
GROUP BY CUBE(currency,account_type)
ORDER BY subtotal_level,currency,account_type;
SELECT SUM(balance) AS direct_total FROM core.accounts WHERE is_active;


 * 