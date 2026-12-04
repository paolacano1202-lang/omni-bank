using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;

CREATE TABLE IF NOT EXISTS core.review_units (
    unit_id integer PRIMARY KEY,
    parent_unit_id integer REFERENCES core.review_units(unit_id),
    unit_name text NOT NULL
);

INSERT INTO core.review_units (unit_id, parent_unit_id, unit_name)
VALUES
    (1, NULL, 'Central'),
    (2, 1, 'Revisión norte'),
    (3, 1, 'Revisión sur'),
    (4, 2, 'Equipo de cuentas')
ON CONFLICT (unit_id) DO NOTHING;

--Recorrido desde la raíz hacia abajo.
-- Central tiene profundidad 0; Revisión norte y Revisión sur, 1;
--Equipo de cuentas, 2. Su ruta es 1 -> 2 -> 4.
WITH RECURSIVE recorrido AS (
    SELECT
        unit_id,
        parent_unit_id,
        unit_name,
        0 AS profundidad,
        unit_id::text AS ruta
    FROM core.review_units
    WHERE parent_unit_id IS NULL

    UNION ALL

    SELECT
        u.unit_id,
        u.parent_unit_id,
        u.unit_name,
        r.profundidad + 1,
        r.ruta || ' -> ' || u.unit_id::text
    FROM core.review_units AS u
    INNER JOIN recorrido AS r
        ON u.parent_unit_id = r.unit_id
)
SELECT unit_id, unit_name, parent_unit_id, profundidad, ruta
FROM recorrido
ORDER BY profundidad, unit_id;

--Verificación: deben alcanzarse las 4 unidades.
WITH RECURSIVE recorrido AS (
    SELECT unit_id, parent_unit_id, unit_name, 0 AS profundidad
    FROM core.review_units
    WHERE parent_unit_id IS NULL
    UNION ALL
    SELECT u.unit_id, u.parent_unit_id, u.unit_name, r.profundidad + 1
    FROM core.review_units AS u
    INNER JOIN recorrido AS r ON u.parent_unit_id = r.unit_id
)
SELECT COUNT(*) AS total_unidades
FROM recorrido;
