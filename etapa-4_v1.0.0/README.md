# Presentation Timer

Temporizador flotante para presentaciones. Portable, sin instalación, sin administrador y sin Internet.

Versión actual: **1.0.0**

## Requisitos de desarrollo

- Windows 10/11 x64
- .NET SDK 10 (LTS), fijado en `global.json`
- Git
- VS Code con la extensión C#

## Comandos

```powershell
.\scripts\build.ps1      # Restaurar y compilar
.\scripts\test.ps1       # Ejecutar pruebas
.\scripts\publish.ps1    # Publicar ejecutable portable en releases\
```

## Uso

- Arrastrar la ventana para moverla.
- Clic derecho para ver opciones.
- `-5` / `+5` ajustan el tiempo durante Ready, Running y Paused.
- Alertas: bambú a los 05:00 y timbre a los 02:00. Colores verde, amarillo, rojo y rojo intermitente al finalizar.
- Modo compacto: solo el contador; los controles aparecen al pasar el mouse.
- Configuración en `%LOCALAPPDATA%\PresentationTimer\settings.json`.
- Registro de errores en `%LOCALAPPDATA%\PresentationTimer\logs\errors.log`.
