# Plan de GitHub Projects — Biblioteca

Crear un Project público llamado **Biblioteca - Sprint 1**, vista Board con estados Pendiente, En proceso y Finalizado, campos Prioridad (Alta/Media/Baja) y Fecha límite (Date). Crear etiquetas `funcionalidad`, `pruebas`, `ci` y `gestion`.

Registrar estos ocho Issues antes de programar. Asignar cada uno al estudiante y fechas reales de entrega (ajustar al calendario de clase):

| # sugerido | Título | Etiqueta | Prioridad | Criterio |
|---|---|---|---|---|
| 1 | Configurar solución MVC y repositorio | gestion | Alta | Solución Biblioteca.Web y Biblioteca.Tests publicada |
| 2 | Configurar workflow de integración continua | ci | Alta | CI restaura, compila y ejecuta pruebas |
| 3 | Registrar libros | funcionalidad | Alta | Título/autor obligatorios, 1–50 ejemplares y título único |
| 4 | Listar libros disponibles | funcionalidad | Media | Mostrar título, autor y ejemplares disponibles |
| 5 | Registrar préstamos | funcionalidad | Alta | Stock disponible, plazo 1–14 y máximo 3 activos por lector |
| 6 | Listar préstamos | funcionalidad | Media | Mostrar lector, libro, fechas y estado |
| 7 | Registrar devoluciones | funcionalidad | Alta | Cambiar estado y recuperar ejemplar |
| 8 | Calcular multa por retraso y cubrir reglas con pruebas | pruebas | Alta | S/ 1.50 por día; casos con y sin retraso |

Dos historias de usuario para pegar en Issues:

**Issue 3 — Registrar libros:** Como bibliotecario, quiero registrar libros con título, autor y cantidad de ejemplares, para mantener actualizado el catálogo. Criterios: título obligatorio; autor obligatorio; ejemplares de 1 a 50; no permitir títulos repetidos.

**Issue 5 — Registrar préstamos:** Como bibliotecario, quiero registrar préstamos, para controlar los ejemplares y limitar los préstamos por lector. Criterios: debe existir stock; plazo de 1 a 14 días; máximo tres préstamos activos por lector; al prestar se descuenta un ejemplar.

## Secuencia de trabajo que debe realizarse en GitHub
1. Publicar la solución inicial en `main`.
2. Por cada Issue, crear una rama desde el Issue, realizar commits que mencionen `#n`, abrir PR hacia `main` con `Closes #n`, esperar CI verde y combinar.
3. No realizar commits de código directamente en `main` después de la publicación inicial.
4. Al menos cuatro PR combinados; se recomienda un PR por Issue para dejar trazabilidad completa.
5. Crear vista Table agrupada por Status, mostrando Prioridad y Fecha límite.

Los números reales de Issues y Pull Requests los asignará GitHub al crear los elementos; sustituir los números sugeridos cuando se redacten los `Closes #n`.
