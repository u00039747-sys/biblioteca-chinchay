# Sistema de préstamos - Biblioteca Municipal San Martín

Aplicación ASP.NET Core MVC con .NET 10 para registrar libros, préstamos, devoluciones y calcular multas de S/ 1.50 por día de retraso. La lógica está centralizada en `BibliotecaServicio` y se verifica con xUnit.

## Estructura
- `Biblioteca.Web`: aplicación MVC y vistas Razor.
- `Biblioteca.Tests`: pruebas unitarias.
- `.github/workflows/ci.yml`: integración continua en push y Pull Request hacia `main`.

## Ejecutar
Requiere SDK .NET 10.
```bash
dotnet restore Biblioteca.slnx
dotnet build Biblioteca.slnx
dotnet test Biblioteca.slnx
dotnet run --project Biblioteca.Web
```

## GitHub Actions
![CI](https://github.com/USUARIO/biblioteca-APELLIDO/actions/workflows/ci.yml/badge.svg)

Reemplace `USUARIO` y `APELLIDO` por los datos reales del repositorio.

## Nota
Los datos se almacenan en memoria, tal como permite el enunciado. Al reiniciar la aplicación se reinician los registros.
