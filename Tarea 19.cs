/*
WITH RECURSIVE linaje AS (
    SELECT
        unit_id,
        parent_unit_id,
        unit_name,
        0 AS profundidad
    FROM core.review_units
    WHERE unit_id = 4

    UNION ALL

    SELECT
        u.unit_id,
        u.parent_unit_id,
        u.unit_name,
        l.profundidad + 1
    FROM core.review_units AS u
    INNER JOIN linaje AS l
        ON u.unit_id = l.parent_unit_id
)
SELECT unit_id, unit_name, parent_unit_id, profundidad
FROM linaje
ORDER BY profundidad;

-- Verificación: el linaje tiene 3 filas (4, 2 y 1).
WITH RECURSIVE linaje AS (
    SELECT unit_id, parent_unit_id, 0 AS profundidad
    FROM core.review_units
    WHERE unit_id = 4
    UNION ALL
    SELECT u.unit_id, u.parent_unit_id, l.profundidad + 1
    FROM core.review_units AS u
    INNER JOIN linaje AS l ON u.unit_id = l.parent_unit_id
)
SELECT COUNT(*) AS total_en_el_linaje
FROM linaje;
 * 