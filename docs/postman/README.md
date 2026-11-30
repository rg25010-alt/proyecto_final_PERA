# Colección Postman - Prueba 2

Archivo: `PERA_Tests.postman_collection.json` (Postman v2.1).

## Uso en la defensa

1. Tener arriba el backend (`http://127.0.0.1:5080/graphql`) y la BD aislada `pera_prueba1`.
2. Importar la colección en Postman.
3. Ejecutar primero la carpeta **0. Autenticación**: guarda los JWT en variables de colección.
4. Ejecutar el resto de carpetas en orden. Cada request tiene aserciones (`Tests`) con el resultado esperado.
5. El caso 8 requiere un JWT de jefatura de otro departamento; la sentencia para crearlo está en la descripción de la colección.

## Nombres reales de triggers (para mostrar en vivo)

| Regla | Trigger real en PostgreSQL |
|---|---|
| CUM >= 7.00 (inscripción) | `trg_validar_cum_inscripcion` |
| CUM >= 7.00 (asignación) | `trg_validar_cum_asignacion` |
| Choque de horarios | `trg_validar_choque_horario_sesion`, `trg_validar_choque_docente_sesion` |
| Límite de UV | `trg_validar_uv_inscripcion` |
| Aprobado / Reprobado | `trg_sincronizar_resultado_pera` |

`trg_actualizar_estado_pera_before_update` y `trg_validar_horario_docente` **no existen** en `database/03_reglas.sql`.

## Evidencia de la ejecución

Los resultados de la corrida están en `/tmp/opencode/evidencia-prueba2/` (`resumen.json`, `respuestas.jsonl`, `verificaciones.txt`). Los 25 casos pasaron sobre `pera_prueba1`.
