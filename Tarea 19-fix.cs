/*
Aprendí que el mismo camino se puede recorrer al revés y que, al hacerlo, cambian las referencias. Si empiezo desde abajo, el punto de partida se vuelve el cero aunque no sea el principio de todo. Entender desde dónde estoy mirando hace que el recorrido tenga sentido.

WITH RECURSIVE lineage AS (
 SELECT unit_id,parent_unit_id,unit_name,0 AS depth
 FROM core.review_units WHERE unit_id=4
 UNION ALL
 SELECT parent.unit_id,parent.parent_unit_id,parent.unit_name,lineage.depth+1
 FROM core.review_units parent JOIN lineage ON lineage.parent_unit_id=parent.unit_id
 WHERE lineage.depth < 10
)
SELECT unit_id,unit_name,depth FROM lineage ORDER BY depth;
 * 