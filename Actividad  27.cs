using System.Collections.Generic;

CREATE ROLE analista NOLOGIN;
CREATE ROLE auditor NOLOGIN;

--Permiso de lectura sobre la tabla de cuentas.
GRANT SELECT ON core.accounts TO analista;
GRANT SELECT ON core.accounts TO auditor;

--Seguridad por fila activada en cuentas.
ALTER TABLE core.accounts ENABLE ROW LEVEL SECURITY;

--El auditor puede ver todas las cuentas.
CREATE POLICY pol_auditor_todo
    ON core.accounts
    FOR SELECT
    TO auditor
    USING (true);

--El analista solo puede ver las cuentas del cliente que se le
-- asigna en su sesión (app.customer_id).
CREATE POLICY pol_analista_su_cliente
    ON core.accounts
    FOR SELECT
    TO analista
    USING (customer_id::text = current_setting('app.customer_id', true));

--Verificación como analista asignado a un cliente:
SET ROLE analista;
SET app.customer_id = '1';
SELECT account_id, customer_id, balance
FROM core.accounts
ORDER BY account_id;
--Solo aparecen las cuentas de ese cliente; las de los demás
-- clientes no se ven, como si no existieran para este rol.
RESET ROLE;