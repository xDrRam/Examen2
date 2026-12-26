SET NAMES utf8mb4;

CREATE TABLE socio (
    id_socio INT AUTO_INCREMENT PRIMARY KEY,
    nombre   VARCHAR(100) NOT NULL,
    activo   TINYINT      NOT NULL DEFAULT 1
);

CREATE TABLE libro (
    id_libro   INT AUTO_INCREMENT PRIMARY KEY,
    titulo     VARCHAR(150) NOT NULL,
    autor      VARCHAR(100) NOT NULL,
    genero     VARCHAR(50)  NOT NULL,
    disponible TINYINT      NOT NULL DEFAULT 1
);

CREATE TABLE prestamo_libro (
    id_prestamo  INT AUTO_INCREMENT PRIMARY KEY,
    id_socio     INT     NOT NULL,
    id_libro     INT     NOT NULL,
    fecha_inicio DATE    NOT NULL,
    fecha_limite DATE    NOT NULL,
    devuelto     TINYINT NOT NULL DEFAULT 0,
    FOREIGN KEY (id_socio) REFERENCES socio (id_socio),
    FOREIGN KEY (id_libro) REFERENCES libro (id_libro)
);

-- Datos de ejemplo
INSERT INTO socio (nombre) VALUES ('Socio de prueba 1'), ('Socio de prueba 2');
INSERT INTO libro (titulo, autor, genero) VALUES
    ('Pedro Páramo', 'Juan Rulfo', 'Novela'),
    ('El laberinto de la soledad', 'Octavio Paz', 'Ensayo'),
    ('Aura', 'Carlos Fuentes', 'Novela');
