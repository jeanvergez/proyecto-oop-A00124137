-- ============================================================
-- Proyecto final POO - Gestión de eventos (PostgreSQL)
-- Jean Paul Vergez Evins - A00124137
-- ============================================================

-- Limpieza (permite volver a ejecutar el script)
DROP TABLE IF EXISTS inscripciones;
DROP TABLE IF EXISTS eventos;
DROP TABLE IF EXISTS asistentes;
DROP TABLE IF EXISTS lugares;

-- ============================================================
-- PARTE 1: TABLAS
-- ============================================================

-- Lugares donde se realizan los eventos
CREATE TABLE lugares (
    id_lugar  SERIAL PRIMARY KEY,
    nombre    VARCHAR(100) NOT NULL UNIQUE,
    ciudad    VARCHAR(60)  NOT NULL,
    capacidad INT          NOT NULL CHECK (capacidad > 0)
);

-- Tabla principal: eventos (cada evento ocurre en un lugar)
CREATE TABLE eventos (
    id_evento SERIAL PRIMARY KEY,
    nombre    VARCHAR(100) NOT NULL,
    categoria VARCHAR(30)  NOT NULL
              CHECK (categoria IN ('Conferencia','Concierto','Taller','Deportivo','Feria')),
    fecha     DATE         NOT NULL,
    precio    NUMERIC(10,2) NOT NULL DEFAULT 0 CHECK (precio >= 0),
    id_lugar  INT          NOT NULL REFERENCES lugares(id_lugar)
);

-- Personas que asisten a los eventos
CREATE TABLE asistentes (
    id_asistente SERIAL PRIMARY KEY,
    nombre       VARCHAR(100) NOT NULL,
    email        VARCHAR(100) NOT NULL UNIQUE,
    telefono     VARCHAR(20)
);

-- Tabla intermedia (muchos a muchos): eventos <-> asistentes
CREATE TABLE inscripciones (
    id_inscripcion    SERIAL PRIMARY KEY,
    id_evento         INT  NOT NULL REFERENCES eventos(id_evento) ON DELETE CASCADE,
    id_asistente      INT  NOT NULL REFERENCES asistentes(id_asistente) ON DELETE CASCADE,
    fecha_inscripcion DATE NOT NULL DEFAULT CURRENT_DATE,
    estado            VARCHAR(20) NOT NULL
                      CHECK (estado IN ('Confirmada','Pendiente','Cancelada')),
    UNIQUE (id_evento, id_asistente)  -- un asistente no se inscribe dos veces al mismo evento
);

-- ============================================================
-- DATOS DE PRUEBA (mínimo 8 por tabla)
-- ============================================================

INSERT INTO lugares (nombre, ciudad, capacidad) VALUES
('Teatro Nacional',                 'Santo Domingo', 1500),
('Estadio Quisqueya',               'Santo Domingo', 14000),
('Centro de Convenciones Santiago', 'Santiago',      800),
('Auditorio Universidad APEC',      'Santo Domingo', 400),
('Palacio de los Deportes',         'Santo Domingo', 5000),
('Parque Iberoamericana',           'Santiago',      3000),
('Salón Los Tamarindos',            'Punta Cana',    300),
('Anfiteatro de Puerto Plata',      'Puerto Plata',  1000);

INSERT INTO eventos (nombre, categoria, fecha, precio, id_lugar) VALUES
('Congreso de Tecnología 2027',    'Conferencia', '2027-02-15', 1500.00, 3),
('Noche de Merengue',              'Concierto',   '2027-03-20', 2500.00, 1),
('Taller de Python',               'Taller',      '2027-01-25',  500.00, 4),
('Maratón de la Ciudad',           'Deportivo',   '2027-04-10',  800.00, 6),
('Feria Gastronómica',             'Feria',       '2027-05-08',  300.00, 6),
('Copa de Béisbol Amateur',        'Deportivo',   '2027-03-05',  400.00, 2),
('Conferencia de Emprendimiento',  'Conferencia', '2027-02-28', 1000.00, 4),
('Taller de Fotografía',           'Taller',      '2027-06-12',    0.00, 7);

INSERT INTO asistentes (nombre, email, telefono) VALUES
('María Pérez',      'maria.perez@mail.com',    '809-555-0101'),
('Juan Rodríguez',   'juan.rodriguez@mail.com', '809-555-0102'),
('Ana Martínez',     'ana.martinez@mail.com',   '829-555-0103'),
('Carlos Santos',    'carlos.santos@mail.com',  '849-555-0104'),
('Laura Gómez',      'laura.gomez@mail.com',    '809-555-0105'),
('Pedro Núñez',      'pedro.nunez@mail.com',    '829-555-0106'),
('Sofía Castillo',   'sofia.castillo@mail.com', '849-555-0107'),
('Luis Fernández',   'luis.fernandez@mail.com', '809-555-0108');

INSERT INTO inscripciones (id_evento, id_asistente, fecha_inscripcion, estado) VALUES
(1, 1, '2027-01-05', 'Confirmada'),
(1, 2, '2027-01-07', 'Confirmada'),
(1, 3, '2027-01-10', 'Pendiente'),
(2, 1, '2027-02-01', 'Confirmada'),
(2, 4, '2027-02-03', 'Confirmada'),
(2, 5, '2027-02-04', 'Cancelada'),
(3, 2, '2027-01-12', 'Confirmada'),
(3, 6, '2027-01-14', 'Confirmada'),
(4, 3, '2027-03-01', 'Confirmada'),
(4, 7, '2027-03-02', 'Pendiente'),
(5, 4, '2027-04-15', 'Confirmada'),
(6, 5, '2027-02-20', 'Confirmada'),
(7, 1, '2027-02-10', 'Confirmada');

-- ============================================================
-- CONSULTAS SELECT
-- ============================================================

-- 1. Todos los eventos ordenados por fecha (ORDER BY)
SELECT * FROM eventos ORDER BY fecha;

-- 2. Eventos de la categoría Conferencia (WHERE)
SELECT nombre, fecha, precio
FROM eventos
WHERE categoria = 'Conferencia';

-- 3. Eventos con precio mayor a 500, del más caro al más barato (WHERE + ORDER BY)
SELECT nombre, categoria, precio
FROM eventos
WHERE precio > 500
ORDER BY precio DESC;

-- 4. Eventos con su lugar (INNER JOIN)
SELECT e.nombre AS evento, l.nombre AS lugar, l.ciudad, e.fecha
FROM eventos e
INNER JOIN lugares l ON e.id_lugar = l.id_lugar
ORDER BY e.fecha;

-- 5. Lugares y cantidad de eventos, incluso los que no tienen (LEFT JOIN + GROUP BY)
SELECT l.nombre AS lugar, COUNT(e.id_evento) AS total_eventos
FROM lugares l
LEFT JOIN eventos e ON l.id_lugar = e.id_lugar
GROUP BY l.nombre
ORDER BY total_eventos DESC;

-- 6. Cantidad de inscritos por evento (INNER JOIN + GROUP BY)
SELECT e.nombre AS evento, COUNT(i.id_inscripcion) AS inscritos
FROM eventos e
INNER JOIN inscripciones i ON e.id_evento = i.id_evento
GROUP BY e.nombre
ORDER BY inscritos DESC;

-- 7. Eventos con 2 o más inscritos (HAVING)
SELECT e.nombre AS evento, COUNT(i.id_inscripcion) AS inscritos
FROM eventos e
INNER JOIN inscripciones i ON e.id_evento = i.id_evento
GROUP BY e.nombre
HAVING COUNT(i.id_inscripcion) >= 2;

-- 8. Asistentes sin ninguna inscripción (LEFT JOIN + IS NULL)
SELECT a.nombre, a.email
FROM asistentes a
LEFT JOIN inscripciones i ON a.id_asistente = i.id_asistente
WHERE i.id_inscripcion IS NULL;

-- 9. Eventos con precio mayor al promedio (subconsulta)
SELECT nombre, precio
FROM eventos
WHERE precio > (SELECT AVG(precio) FROM eventos)
ORDER BY precio DESC;

-- 10. Ingresos de inscripciones confirmadas por evento (SUM + JOIN + GROUP BY)
SELECT e.nombre AS evento, SUM(e.precio) AS ingresos
FROM eventos e
INNER JOIN inscripciones i ON e.id_evento = i.id_evento
WHERE i.estado = 'Confirmada'
GROUP BY e.nombre
ORDER BY ingresos DESC;

-- 11. Asistentes inscritos en algún concierto (subconsulta con IN)
SELECT nombre, email
FROM asistentes
WHERE id_asistente IN (
    SELECT i.id_asistente
    FROM inscripciones i
    INNER JOIN eventos e ON i.id_evento = e.id_evento
    WHERE e.categoria = 'Concierto'
);

-- 12. Precio promedio por categoría (AVG + GROUP BY)
SELECT categoria, ROUND(AVG(precio), 2) AS precio_promedio
FROM eventos
GROUP BY categoria
ORDER BY precio_promedio DESC;
