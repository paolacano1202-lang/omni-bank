/*
 Aprendí que un resumen puede acompañar al detalle sin estorbarlo: en la misma mirada puedo ver cada movimiento y también cómo va su cuenta en ese mes. Eso ahorra tiempo y evita tener que ir y venir entre una consulta y otra para entender lo que está pasando.

SELECT indexname FROM pg_indexes
WHERE schemaname='analytics' AND tablename='mv_monthly_account_volume'
  AND indexname='uq_mv_monthly_account_volume';
REFRESH MATERIALIZED VIEW CONCURRENTLY analytics.mv_monthly_account_volume;
SELECT month,COUNT(*) AS account_month_groups,
       SUM(tx_count) AS transaction_count,SUM(gross_volume) AS gross_volume
FROM analytics.mv_monthly_account_volume
GROUP BY month ORDER BY month;
SELECT date_trunc('month',tx_timestamp)::date AS month,
       COUNT(*) AS transaction_count,SUM(amount) AS gross_volume
FROM core.transactions GROUP BY 1 ORDER BY 1;
SELECT COUNT(*) AS account_count FROM analytics.vw_customer_activity;
 * 
