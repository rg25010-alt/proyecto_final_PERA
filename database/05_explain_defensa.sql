-- ---------------------------------------------------------------------------
-- SIGTRA · PERA — evidencia de planes de ejecución para la defensa (criterio B9)
-- ---------------------------------------------------------------------------
-- Solo lectura: no crea, modifica ni elimina datos. Se ejecuta sobre una BD
-- ya cargada con 01_esquema.sql → 02_seeds.sql → 03_reglas.sql →
-- 04_demo_presentacion.sql.
--
-- Ejecutar desde la raíz del repositorio (la contraseña se toma del entorno).
--
-- Desde el host:
--   export PGPASSWORD="$(grep '^POSTGRES_PASSWORD=' .env | cut -d= -f2-)"
--   psql "postgresql://pera_user@localhost:5433/pera_db" \
--     -f database/05_explain_defensa.sql \
--     > ~/Escritorio/PERA_evidencia-explain.txt 2>&1
--
-- Dentro del contenedor:
--   docker exec -i pera-postgres psql -U pera_user -d pera_db -f - \
--     < database/05_explain_defensa.sql \
--     > ~/Escritorio/PERA_evidencia-explain.txt 2>&1
-- ---------------------------------------------------------------------------

\pset pager off
\timing on

\echo '==========================================================================='
\echo 'SIGTRA PERA · EXPLAIN (ANALYZE, BUFFERS) — consultas representativas'
\echo '==========================================================================='

\echo ''
\echo '--- 0. Volumen de datos de la BD utilizada --------------------------------'
SELECT 'estudiantes' AS tabla, count(*) AS filas FROM estudiantes
UNION ALL SELECT 'usuarios', count(*) FROM usuarios
UNION ALL SELECT 'carreras', count(*) FROM carreras
UNION ALL SELECT 'inscripciones', count(*) FROM inscripciones
UNION ALL SELECT 'asignaciones_tutoria', count(*) FROM asignaciones_tutoria
UNION ALL SELECT 'sesiones_tutoria', count(*) FROM sesiones_tutoria
UNION ALL SELECT 'notificaciones', count(*) FROM notificaciones
ORDER BY tabla;

\echo ''
\echo '--- 1. Busqueda exacta por carnet (soporta miExpediente / expedientes) -----'
\echo 'Indice esperado: estudiantes_pkey (carnet).'
EXPLAIN (ANALYZE, BUFFERS)
SELECT e.carnet,
       u.nombres,
       u.apellidos,
       c.nombre_carrera,
       e.cum_actual
FROM estudiantes e
JOIN usuarios u ON u.id_usuario = e.id_usuario
JOIN carreras c ON c.id_carrera = e.id_carrera
WHERE e.carnet = 'PE26001';

\echo ''
\echo '--- 2. Expediente propio del usuario autenticado (query miExpediente) ------'
\echo 'Indice esperado: estudiantes_id_usuario_key (UNIQUE).'
EXPLAIN (ANALYZE, BUFFERS)
SELECT e.carnet,
       u.nombres,
       u.apellidos,
       u.correo,
       e.cum_actual,
       c.nombre_carrera
FROM estudiantes e
JOIN usuarios u ON u.id_usuario = e.id_usuario
JOIN carreras c ON c.id_carrera = e.id_carrera
WHERE e.id_usuario = 8;

\echo ''
\echo '--- 3. UV activas del ciclo por carnet + periodo ---------------------------'
\echo 'Indice esperado: ix_inscripciones_carnet_periodo (carnet, periodo).'
EXPLAIN (ANALYZE, BUFFERS)
SELECT i.carnet_estudiante,
       sum(a.unidades_valorativas) AS uv_activas
FROM inscripciones i
JOIN asignaturas a ON a.id_asignatura = i.id_asignatura
WHERE i.carnet_estudiante = 'PE26001'
  AND i.periodo_academico = '2026-1'
  AND i.estado = 'Activa'
GROUP BY i.carnet_estudiante;

\echo ''
\echo '--- 4. Solapamiento de horarios (logica de los triggers de sesion) ---------'
\echo 'Consulta equivalent a fn_validar_choque_horario_sesion / _docente_sesion.'
\echo 'Indice esperado: ix_sesiones_fechas (fecha_inicio, fecha_fin).'
EXPLAIN (ANALYZE, BUFFERS)
SELECT s.id_sesion,
       s.fecha_inicio,
       s.fecha_fin
FROM sesiones_tutoria s
WHERE s.estado_sesion IN ('Programada', 'Reprogramada')
  AND tstzrange(s.fecha_inicio, s.fecha_fin, '[)')
      && tstzrange('2026-12-01T08:00:00+00', '2026-12-01T10:00:00+00', '[)');

\echo ''
\echo '--- 5. Docente con sesiones solapadas (join del trigger de docente) --------'
\echo 'Indices esperados: ix_sesion_docentes_docente e ix_sesiones_fechas.'
EXPLAIN (ANALYZE, BUFFERS)
SELECT sd.id_docente,
       s.id_sesion
FROM sesion_docentes sd
JOIN sesiones_tutoria s ON s.id_sesion = sd.id_sesion
WHERE sd.id_docente = 1
  AND sd.id_sesion <> 1
  AND s.estado_sesion IN ('Programada', 'Reprogramada')
  AND tstzrange(s.fecha_inicio, s.fecha_fin, '[)')
      && tstzrange('2026-12-01T08:00:00+00', '2026-12-01T10:00:00+00', '[)');

\echo ''
\echo '--- 6. Asignaciones por estudiante y periodo (listado / reportes) ----------'
\echo 'Indices esperados: ix_asignaciones_estudiante y/uq_asignacion_intento.'
EXPLAIN (ANALYZE, BUFFERS)
SELECT a.id_asignacion,
       a.carnet_estudiante,
       a.periodo_academico,
       a.numero_intento,
       a.nota_final,
       a.estado_pera,
       count(ad.id_docente) AS cantidad_tutores
FROM asignaciones_tutoria a
LEFT JOIN asignacion_docentes ad ON ad.id_asignacion = a.id_asignacion
WHERE a.carnet_estudiante = 'PE26001'
  AND a.periodo_academico = '2026-1'
GROUP BY a.id_asignacion,
         a.carnet_estudiante,
         a.periodo_academico,
         a.numero_intento,
         a.nota_final,
         a.estado_pera
ORDER BY a.id_asignacion;

\echo ''
\echo '--- 7. Reporte de resultados por periodo (dashboardPera) -------------------'
\echo 'Filtro representativo por periodo; sin indice dedicado, se documenta el plan.'
EXPLAIN (ANALYZE, BUFFERS)
SELECT a.periodo_academico,
       count(*) AS total_procesos,
       count(*) FILTER (WHERE a.estado_pera = 'Aprobado') AS aprobados,
       count(*) FILTER (WHERE a.estado_pera = 'Reprobado') AS reprobados,
       count(*) FILTER (WHERE a.estado_pera = 'En Curso') AS en_curso,
       round(avg(a.nota_final), 2) AS promedio_nota_final
FROM asignaciones_tutoria a
WHERE a.periodo_academico = '2026-1'
GROUP BY a.periodo_academico;

\echo ''
\echo '--- 8. Notificaciones del destinatario (bandeja del estudiante) -----------'
\echo 'Indice esperado: ix_notificaciones_destino_estado (id_usuario_destino, estado_envio).'
EXPLAIN (ANALYZE, BUFFERS)
SELECT n.id_notificacion,
       n.tipo,
       n.mensaje,
       n.fecha_programada,
       n.estado_envio
FROM notificaciones n
WHERE n.id_usuario_destino = 8
  AND n.estado_envio = 'Pendiente'
ORDER BY n.fecha_programada DESC
LIMIT 20;

\echo ''
\echo '--- 9. Funciones y triggers reales (verificacion de nombres) ---------------'
SELECT p.proname AS funcion,
       CASE p.prorettype::regtype::text WHEN 'trigger' THEN 'trigger' ELSE p.prorettype::regtype::text END AS retorno
FROM pg_proc p
JOIN pg_namespace n ON n.oid = p.pronamespace
WHERE n.nspname = 'public'
  AND p.proname LIKE 'fn_%'
ORDER BY p.proname;

SELECT c.relname AS tabla,
       t.tgname AS trigger,
       pg_get_triggerdef(t.oid) AS definicion
FROM pg_trigger t
JOIN pg_class c ON c.oid = t.tgrelid
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE n.nspname = 'public'
  AND NOT t.tgisinternal
ORDER BY c.relname, t.tgname;

\timing off
\echo '==========================================================================='
\echo 'Fin de la evidencia.'
