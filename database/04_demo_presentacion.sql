BEGIN;


-- Jefatura
INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'JEFATURA'),
    1,
    'Ana María',
    'Martínez López',
    'jefatura.ingenieria@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;


-- Docente
INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'DOCENTE'),
    1,
    'Carlos Alberto',
    'Hernández',
    'docente.ingenieria@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO docentes
(id_usuario, id_departamento, codigo_docente, activo)
VALUES
(
    (SELECT id_usuario FROM usuarios
     WHERE correo = 'docente.ingenieria@pera.test'),
    1,
    'DOC-ING-01',
    true
)
ON CONFLICT DO NOTHING;


-- Estudiante 1
INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Pedro Antonio',
    'Escobar',
    'pe26001@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'PE26001',
    1,
    (SELECT id_usuario FROM usuarios WHERE correo = 'pe26001@ues.edu.sv'),
    'pe26001@ues.edu.sv',
    6.25,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;


-- Estudiante 2
INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Laura Sofía',
    'Martínez',
    'lm26002@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'LM26002',
    1,
    (SELECT id_usuario FROM usuarios WHERE correo = 'lm26002@ues.edu.sv'),
    'lm26002@ues.edu.sv',
    6.72,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;



-- 2 MEDICINA

INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'JEFATURA'),
    3,
    'Marta Elena',
    'López Rivera',
    'jefatura.medicina@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'DOCENTE'),
    3,
    'Luis Fernando',
    'Rivera',
    'docente.medicina@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO docentes
(id_usuario, id_departamento, codigo_docente, activo)
VALUES
(
    (SELECT id_usuario FROM usuarios
     WHERE correo = 'docente.medicina@pera.test'),
    3,
    'DOC-MED-01',
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Mario Roberto',
    'Reyes',
    'mr26003@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'MR26003',
    31,
    (SELECT id_usuario FROM usuarios WHERE correo = 'mr26003@ues.edu.sv'),
    'mr26003@ues.edu.sv',
    6.15,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Andrea Carolina',
    'Cruz',
    'ac26004@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'AC26004',
    31,
    (SELECT id_usuario FROM usuarios WHERE correo = 'ac26004@ues.edu.sv'),
    'ac26004@ues.edu.sv',
    6.85,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;




-- 3 CIENCIAS ECONOMICAS


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'JEFATURA'),
    4,
    'Claudia Patricia',
    'Flores',
    'jefatura.economia@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'DOCENTE'),
    4,
    'José Manuel',
    'Romero',
    'docente.economia@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO docentes
(id_usuario, id_departamento, codigo_docente, activo)
VALUES
(
    (SELECT id_usuario FROM usuarios
     WHERE correo = 'docente.economia@pera.test'),
    4,
    'DOC-ECO-01',
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Eduardo Carlos',
    'Méndez',
    'ec26005@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'EC26005',
    15,
    (SELECT id_usuario FROM usuarios WHERE correo = 'ec26005@ues.edu.sv'),
    'ec26005@ues.edu.sv',
    6.32,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Daniela Patricia',
    'Rivas',
    'dp26006@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'DP26006',
    15,
    (SELECT id_usuario FROM usuarios WHERE correo = 'dp26006@ues.edu.sv'),
    'dp26006@ues.edu.sv',
    6.60,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;




-- 4 CIENCIAS Y HUMANIDADES


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'JEFATURA'),
    5,
    'Patricia Isabel',
    'Gómez',
    'jefatura.humanidades@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'DOCENTE'),
    5,
    'Sofía Beatriz',
    'Morales',
    'docente.humanidades@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO docentes
(id_usuario, id_departamento, codigo_docente, activo)
VALUES
(
    (SELECT id_usuario FROM usuarios
     WHERE correo = 'docente.humanidades@pera.test'),
    5,
    'DOC-HUM-01',
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Héctor Vladimir',
    'Vásquez',
    'hv26007@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'HV26007',
    148,
    (SELECT id_usuario FROM usuarios WHERE correo = 'hv26007@ues.edu.sv'),
    'hv26007@ues.edu.sv',
    6.45,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Sandra Gabriela',
    'Gómez',
    'sg26008@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'SG26008',
    148,
    (SELECT id_usuario FROM usuarios WHERE correo = 'sg26008@ues.edu.sv'),
    'sg26008@ues.edu.sv',
    6.90,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;



-- 5 JURISPRUDENCIA Y CIENCIAS SOCIALES


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'JEFATURA'),
    6,
    'Elena María',
    'Cruz',
    'jefatura.jurisprudencia@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'DOCENTE'),
    6,
    'Marco Antonio',
    'Díaz',
    'docente.jurisprudencia@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO docentes
(id_usuario, id_departamento, codigo_docente, activo)
VALUES
(
    (SELECT id_usuario FROM usuarios
     WHERE correo = 'docente.jurisprudencia@pera.test'),
    6,
    'DOC-JUR-01',
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Carlos Javier',
    'López',
    'cj26009@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'CJ26009',
    50,
    (SELECT id_usuario FROM usuarios WHERE correo = 'cj26009@ues.edu.sv'),
    'cj26009@ues.edu.sv',
    6.28,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Rosa Teresa',
    'Molina',
    'rt26010@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'RT26010',
    50,
    (SELECT id_usuario FROM usuarios WHERE correo = 'rt26010@ues.edu.sv'),
    'rt26010@ues.edu.sv',
    6.68,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;




-- 6 CIENCIAS AGRONOMICAS


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'JEFATURA'),
    7,
    'Rosa María',
    'Martínez',
    'jefatura.agronomia@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'DOCENTE'),
    7,
    'Daniel Ernesto',
    'Portillo',
    'docente.agronomia@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO docentes
(id_usuario, id_departamento, codigo_docente, activo)
VALUES
(
    (SELECT id_usuario FROM usuarios
     WHERE correo = 'docente.agronomia@pera.test'),
    7,
    'DOC-AGR-01',
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Alejandro Gabriel',
    'Fuentes',
    'ag26011@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'AG26011',
    67,
    (SELECT id_usuario FROM usuarios WHERE correo = 'ag26011@ues.edu.sv'),
    'ag26011@ues.edu.sv',
    6.10,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Juan Pablo',
    'Castillo',
    'jp26012@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'JP26012',
    67,
    (SELECT id_usuario FROM usuarios WHERE correo = 'jp26012@ues.edu.sv'),
    'jp26012@ues.edu.sv',
    6.55,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;




-- 7 CIENCIAS NATURALES Y MATEMATICA


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'JEFATURA'),
    8,
    'Laura Patricia',
    'Sánchez',
    'jefatura.matematica@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'DOCENTE'),
    8,
    'Miguel Ángel',
    'Torres',
    'docente.matematica@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO docentes
(id_usuario, id_departamento, codigo_docente, activo)
VALUES
(
    (SELECT id_usuario FROM usuarios
     WHERE correo = 'docente.matematica@pera.test'),
    8,
    'DOC-MAT-01',
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Natalia Marcela',
    'Morales',
    'nm26013@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'NM26013',
    85,
    (SELECT id_usuario FROM usuarios WHERE correo = 'nm26013@ues.edu.sv'),
    'nm26013@ues.edu.sv',
    6.40,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Fernando Salvador',
    'García',
    'fs26014@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'FS26014',
    85,
    (SELECT id_usuario FROM usuarios WHERE correo = 'fs26014@ues.edu.sv'),
    'fs26014@ues.edu.sv',
    6.88,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;



-- 8 QUIMICA Y FARMACIA


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'JEFATURA'),
    9,
    'Beatriz Elena',
    'Hernández',
    'jefatura.farmacia@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, id_departamento, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'DOCENTE'),
    9,
    'Ricardo Antonio',
    'Molina',
    'docente.farmacia@pera.test',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO docentes
(id_usuario, id_departamento, codigo_docente, activo)
VALUES
(
    (SELECT id_usuario FROM usuarios
     WHERE correo = 'docente.farmacia@pera.test'),
    9,
    'DOC-QF-01',
    true
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Quenia Fernanda',
    'Alvarado',
    'qf26015@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'QF26015',
    118,
    (SELECT id_usuario FROM usuarios WHERE correo = 'qf26015@ues.edu.sv'),
    'qf26015@ues.edu.sv',
    6.22,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;


INSERT INTO usuarios
(id_rol, nombres, apellidos, correo, clave_hash, activo)
VALUES
(
    (SELECT id_rol FROM roles WHERE codigo = 'ESTUDIANTE'),
    'Carlos Mauricio',
    'Méndez',
    'cm26016@ues.edu.sv',
    (SELECT clave_hash FROM usuarios WHERE correo = 'coordinacion@pera.test'),
    true
)
ON CONFLICT DO NOTHING;

INSERT INTO estudiantes
(carnet, id_carrera, id_usuario, correo_contacto, cum_actual, id_usuario_registra)
VALUES
(
    'CM26016',
    118,
    (SELECT id_usuario FROM usuarios WHERE correo = 'cm26016@ues.edu.sv'),
    'cm26016@ues.edu.sv',
    6.75,
    (SELECT u.id_usuario
     FROM usuarios u
     JOIN roles r ON r.id_rol = u.id_rol
     WHERE r.codigo = 'ADMIN_ACADEMICA'
     LIMIT 1)
)
ON CONFLICT DO NOTHING;


COMMIT;