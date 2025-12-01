--trae listado de mesas
SELECT * FROM mesas;

--trae una reserva (debe reemplazar 'Nav1' por @codigo para ejecutar la consulta con el parámetro correspondiente)
SELECT codigo,mesas.nombre as mesa,reservas.nombre as cliente,n_comensales as comensales, evento FROM reservas JOIN mesas ON mesas.id=reservas.id_mesa WHERE codigo='Nav1'; 

--devuelve 1 si existe una reserva con ese codigo de reserva (debe reemplazar 'Nav1' por @codigo para ejecutar la consulta con el parámetro correspondiente)
SELECT COUNT (id)  as contador FROM reservas  WHERE codigo='Nav1'; 

--devuelve 1 si existe una reserva con mesa - evento (debe reemplazar '1' por @IdMesa y '0' por @evento)
SELECT COUNT (id)  as contador  FROM reservas  WHERE id_mesa=1 and evento=0;

--alta reserva (debe reemplazar los valores después de la clausula VALUE por los que correspondan )
INSERT INTO  reservas (id_mesa, n_comensales,codigo,nombre,evento)
VALUES (1,5, 'Nav2','Juan Pablo',1);

--modificacion reserva (debe reemplazar los valores por los que correspondan )
UPDATE reservas SET id_mesa=1,n_comensales=4,codigo='nav3',nombre='JuanPerez',evento=0 WHERE id=2;

--delete reserva (debe reemplazar el valor '2' por el @id)
DELETE FROM reservas WHERE id=2;