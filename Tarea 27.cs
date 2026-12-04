using System.Collections.Generic;

ALTER TABLE core.accounts ENABLE ROW LEVEL SECURITY;

GRANT SELECT ON core.accounts TO analista;

--Política modificada: se retira la anterior y se deja una sola
-- regla clara para el rol analista, ver únicamente las cuentas
-- de su cliente asignado.
DROP POLICY IF EXISTS pol_analista_su_cliente ON core.accounts;

CREATE POLICY pol_analista_solo_su_cliente
    ON core.accounts
    FOR SELECT
    TO analista
    USING (customer_id::text = current_setting('app.customer_id', true));

--Verificación: primero el total sin restricciones y después
-- lo que ve el analista. La diferencia entre ambas consultas es
-- justo el efecto de la política.
SELECT COUNT(*) AS total_cuentas_sin_restriccion
FROM core.accounts;

SET ROLE analista;
SET app.customer_id = '1';
SELECT account_id, customer_id, balance
FROM core.accounts
ORDER BY account_id;
SELECT COUNT(*) AS cuentas_que_ve_el_analista
FROM core.accounts;
RESET ROLE;