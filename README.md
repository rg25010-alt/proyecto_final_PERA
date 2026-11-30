# SIGTRA · PERA

Sistema web de orientación y tutorías de la Facultad de Medicina y Formación Universitaria (FMO-UES).

Incluye frontend Angular, backend GraphQL (ASP.NET Core HotChocolate), PostgreSQL, Mailpit (correo local) y pgAdmin.

## 1. Puesta en marcha con Docker

Requisitos: Docker y Docker Compose.

```bash
cp .env.example .env
# Editar .env: reemplazar <password> y la clave JWT (mínimo 32 caracteres).
docker compose --env-file .env -f infra/docker-compose.yml up -d --build
```

Frontend: <http://localhost:4200>. La SPA redirige `/graphql` al backend mediante nginx, así que no hace falta publicar el backend para usar la interfaz.

### Puertos

| Servicio | URL host | Uso |
| --- | --- | --- |
| Frontend | `http://localhost:4200` | Aplicación Angular servida por nginx. |
| GraphQL backend | `http://localhost:5080/graphql` | API; también accesible desde el proxy del frontend. |
| PostgreSQL | `localhost:5433` | Base `pera_db`, usuario `pera_user`. |
| Mailpit web | `http://localhost:8026` | Bandeja de correos de prueba. |
| Mailpit SMTP | `localhost:1125` | Envío local (sin autenticación). |
| pgAdmin | `http://localhost:5051` | Administración de PostgreSQL. |

Los puertos se configuran en `.env.example` y `infra/docker-compose.yml` (5432, 8025 y 5050 están ocupados en el equipo de desarrollo).

Para recargar la demostración desde cero (esto **borra el volumen** de PostgreSQL):

```bash
docker compose --env-file .env -f infra/docker-compose.yml down -v
docker compose --env-file .env -f infra/docker-compose.yml up -d --build
```

`04_demo_presentacion.sql` solo se ejecuta cuando el volumen `pera_data` está vacío. El worker de correo revisa las notificaciones pendientes cada 20 segundos.

## 2. Usuarios de demostración

Contraseña compartida: `PERA-Demo-2026!SoloPruebas`.

| Rol | Correo |
| --- | --- |
| Administración académica | `admin@pera.test` |
| Coordinación PERA | `coordinacion@pera.test` |
| Jefatura (base) | `jefatura@pera.test` |
| Docente (base) | `docente@pera.test` |
| Estudiante (base) | `estudiante@pera.test` |

Datos de presentación (`04_demo_presentacion.sql`):

- Jefaturas: `jefatura.ingenieria@pera.test`, `jefatura.medicina@pera.test`, `jefatura.economia@pera.test`, `jefatura.humanidades@pera.test`, `jefatura.jurisprudencia@pera.test`, `jefatura.agronomia@pera.test`, `jefatura.matematica@pera.test`, `jefatura.farmacia@pera.test`.
- Docentes: `docente.ingenieria@pera.test`, `docente.medicina@pera.test`, `docente.economia@pera.test`, `docente.humanidades@pera.test`, `docente.jurisprudencia@pera.test`, `docente.agronomia@pera.test`, `docente.matematica@pera.test`, `docente.farmacia@pera.test`.
- Estudiantes: `pe26001@ues.edu.sv`, `lm26002@ues.edu.sv`, `mr26003@ues.edu.sv`, `ac26004@ues.edu.sv`, `ec26005@ues.edu.sv`, `dp26006@ues.edu.sv`, `hv26007@ues.edu.sv`, `sg26008@ues.edu.sv`, `cj26009@ues.edu.sv`, `rt26010@ues.edu.sv`, `ag26011@ues.edu.sv`, `jp26012@ues.edu.sv`, `nm26013@ues.edu.sv`, `fs26014@ues.edu.sv`, `qf26015@ues.edu.sv`, `cm26016@ues.edu.sv`.

Para la vista “Mi PERA” se recomienda `pe26001@ues.edu.sv` (Pedro Antonio Escobar, CUM 6.25, carrera Ingeniería de Sistemas Informáticos, tope de 16 UV).

## 3. Desarrollo local sin contenedores

Con PostgreSQL y .NET 10 instalados:

```bash
# Backend
export ASPNETCORE_URLS=http://127.0.0.1:5080
export ConnectionStrings__Default='Host=localhost;Port=5433;Database=pera_db;Username=pera_user;Password=<password>;TrustServerCertificate=true'
export Jwt__Key='pera-sigtra-key-000000000000000000000000000'
dotnet run --project pera-backend

# Frontend (en otra terminal)
cd pera-frontend
npm install
npm start
```

`npm start` usa `proxy.conf.json` y envía `/graphql` a `http://127.0.0.1:5080`. Ver [README del frontend](pera-frontend/README.md) para build y tests.

## 4. Pruebas y evidencia

- [Colección Postman de Prueba 2](docs/postman/README.md): reglas negativas y de estrés lógico (requiere una BD sembrada para esos casos; **no** la demo final).

La evidencia de planes de ejecución y las notas de consolidación se dejaron
fuera del repositorio, en `/home/carlos/Escritorio/`, para no incorporarlas al
historial de Git:

- `PERA_05_explain_defensa.sql` y `PERA_evidencia-explain.txt`.
- `PERA_evidencia-explain.md`: resumen de los planes.
- `PERA_notas-defensa.md`: diferencias entre Prueba 2 y la implementación final.
- `PERA_auditoria-frontend.md`: estados `loading`/`error`, responsividad y verificaciones.

## 5. Estructura

```
database/        01 esquema, 02 seeds, 03 reglas (funciones/triggers), 04 demo
infra/           docker-compose.yml
pera-backend/    API GraphQL por dominios, seguridad y worker de correo
pera-frontend/   Angular: páginas, servicios de dominio, guards y estilos
docs/            Postman
```
