# Presentation Timer
# DEVELOPMENT_PLAN.md

## Plan de Desarrollo v1.1

| Campo | Valor |
|---|---|
| Proyecto | Presentation Timer |
| Producto objetivo | v1.0.0 |
| Documento | DEVELOPMENT_PLAN.md |
| Revisión del documento | 1.1 |
| Plataforma | Windows 10/11 x64 |
| Lenguaje | C# |
| Interfaz | WPF |
| Arquitectura | MVVM |
| Distribución | Portable, ejecutable único |
| Instalación | No requerida |
| Administrador | No requerido |
| Conectividad | Offline |
| Estado | Propuesta para aprobación |
| Referencia funcional | SPECIFICATION.md |

---

# 1. Objetivo

Establecer el plan técnico para desarrollar,
probar y publicar Presentation Timer v1.0.

El desarrollo será incremental y controlado.

Cada etapa deberá generar una versión funcional,
compilable y verificable.

## 1.1 Principios obligatorios

1. Mantener una versión estable.
2. Implementar cambios pequeños.
3. Separar lógica e interfaz.
4. Automatizar pruebas.
5. Validar portabilidad desde el inicio.
6. No introducir dependencias innecesarias.
7. Mantener compatibilidad Windows.
8. No requerir privilegios administrativos.
9. No depender de Internet.
10. Evitar regresiones.

## 1.2 Jerarquía documental

1. SPECIFICATION.md
2. DEVELOPMENT_PLAN.md
3. ARCHITECTURE.md
4. TEST_PLAN.md

La especificación funcional define
el comportamiento esperado.

Las decisiones técnicas deberán respetarla.

Las contradicciones deberán resolverse
antes de implementar cambios.

---

# 2. Arquitectura técnica

## 2.1 Tecnologías

| Componente | Tecnología |
|---|---|
| Lenguaje | C# |
| Plataforma | .NET LTS |
| Interfaz | WPF |
| Patrón | MVVM |
| Motor de tiempo | Stopwatch |
| Configuración | JSON |
| Pruebas | xUnit |
| Control de versiones | Git |
| Publicación | Self-contained |
| Empaquetado | Single-file |
| Arquitectura objetivo | win-x64 |

La versión exacta de .NET deberá fijarse
en la Etapa 0 y registrarse en el proyecto.

## 2.2 Separación de responsabilidades

La solución se dividirá en tres proyectos.

### PresentationTimer.Core

Biblioteca independiente de la interfaz.

Responsabilidades:

- Lógica del temporizador.
- Gestión de estados.
- Ajustes de tiempo.
- Evaluación de alertas.
- Validación de límites.

No deberá depender de WPF.

### PresentationTimer.App

Aplicación WPF.

Responsabilidades:

- Interfaz gráfica.
- Ventana flotante.
- Controles.
- Audio.
- Monitores.
- Configuración.
- Integración con Windows.

### PresentationTimer.Tests

Proyecto de pruebas automatizadas.

Responsabilidades:

- Pruebas del temporizador.
- Pruebas de alertas.
- Pruebas de estados.
- Pruebas de límites.
- Pruebas de configuración.

---

# 3. Estructura del repositorio

PresentationTimer/
│
├── README.md
├── SPECIFICATION.md
├── DEVELOPMENT_PLAN.md
├── ARCHITECTURE.md
├── TEST_PLAN.md
├── CHANGELOG.md
├── .gitignore
│
├── src/
│   │
│   ├── PresentationTimer.Core/
│   │   ├── Models/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   └── Enums/
│   │
│   └── PresentationTimer.App/
│       ├── Views/
│       ├── ViewModels/
│       ├── Services/
│       ├── Resources/
│       └── Configuration/
│
├── tests/
│   └── PresentationTimer.Tests/
│
├── scripts/
│   ├── build.ps1
│   ├── test.ps1
│   └── publish.ps1
│
└── releases/

---

# 4. Estrategia de desarrollo

## 4.1 Etapas

| Etapa | Versión | Objetivo |
|---|---|---|
| 0 | Base | Preparación y portabilidad |
| 1 | v0.1.0 | Núcleo del temporizador |
| 2 | v0.2.0 | Gestión dinámica del tiempo |
| 3 | v0.3.0 | Alertas e interfaz |
| 4 | v1.0.0 | Integración y publicación |

## 4.2 Política de avance

Cada etapa deberá cumplir:

- Compilación exitosa.
- Pruebas unitarias aprobadas.
- Pruebas funcionales aprobadas.
- Sin errores críticos.
- Documentación actualizada.
- Commit registrado.
- Etiqueta de versión estable.
- Aprobación para continuar.

No avanzar con errores críticos pendientes.

---

# 5. ETAPA 0
## Preparación del proyecto

### Objetivo

Crear una solución compilable, organizada
y capaz de generar un ejecutable portable.

### DEV-0001: Validar entorno

Comprobar:

- Windows 10/11.
- .NET SDK.
- Git.
- Herramientas de compilación WPF.

Comandos:

    dotnet --info
    dotnet --list-sdks
    git --version

### DEV-0002: Seleccionar versión de .NET

Criterios:

- Soporte vigente.
- Compatibilidad con Windows.
- Compatibilidad con WPF.
- Soporte de publicación single-file.
- Seguridad y mantenimiento.

Registrar versión seleccionada.

### DEV-0003: Crear repositorio Git

    git init
    git branch -M main

Crear rama de desarrollo:

    git checkout -b develop

### DEV-0004: Crear solución

    dotnet new sln -n PresentationTimer

Crear biblioteca Core:

    dotnet new classlib -n PresentationTimer.Core -o src/PresentationTimer.Core

Crear aplicación WPF:

    dotnet new wpf -n PresentationTimer.App -o src/PresentationTimer.App

Crear proyecto de pruebas:

    dotnet new xunit -n PresentationTimer.Tests -o tests/PresentationTimer.Tests

### DEV-0005: Configurar referencias

PresentationTimer.App deberá referenciar:

    PresentationTimer.Core

PresentationTimer.Tests deberá referenciar:

    PresentationTimer.Core

Evitar referencias circulares.

### DEV-0006: Primera compilación

    dotnet restore
    dotnet build -c Debug

Resultado esperado:

    Build succeeded.

### DEV-0007: Primera publicación portable

Generar un ejecutable self-contained
y single-file para Windows x64.

Comando:

    dotnet publish src/PresentationTimer.App/PresentationTimer.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o releases/portable-test

### DEV-0008: Validar portabilidad

Pruebas:

- Ejecutar desde carpeta personal.
- Ejecutar sin administrador.
- Ejecutar sin Internet.
- Ejecutar sin instalar .NET.
- Ejecutar sin instalador.

Validar que no existan archivos auxiliares
obligatorios fuera del ejecutable.

### Criterios de aceptación

- [ ] Solución creada.
- [ ] Core independiente.
- [ ] Aplicación WPF creada.
- [ ] Proyecto de pruebas creado.
- [ ] Compilación exitosa.
- [ ] Ejecutable portable generado.
- [ ] Ejecución sin administrador.
- [ ] Ejecución sin instalación.
- [ ] Commit inicial registrado.

### Entregable

Base técnica validada.

---

# 6. ETAPA 1
## Núcleo del temporizador

Versión:

    v0.1.0

### Objetivo

Implementar un motor de cuenta regresiva
preciso e independiente de la interfaz.

### DEV-0101: Definir estados

Estados:

    Ready
    Running
    Paused
    Finished

Transiciones:

    Ready -> Running
    Running -> Paused
    Paused -> Running
    Running -> Finished
    Finished -> Ready

Reset deberá funcionar desde
los estados admitidos.

### DEV-0102: Implementar TimerService

Responsabilidades:

- Configurar duración.
- Iniciar.
- Pausar.
- Continuar.
- Reiniciar.
- Obtener tiempo restante.
- Notificar cambios.

Métodos:

    Start()
    Pause()
    Resume()
    Reset()
    GetRemainingTime()

### DEV-0103: Precisión

Utilizar Stopwatch.

No utilizar eventos periódicos
para descontar segundos.

La interfaz consultará el tiempo
restante y actualizará su visualización.

### DEV-0104: Crear MainViewModel

Propiedades:

    RemainingTime
    DisplayTime
    CurrentState

Comandos:

    StartCommand
    PauseCommand
    ResumeCommand
    ResetCommand

### DEV-0105: Crear ventana flotante

Características:

- Sin barra de título.
- Fondo oscuro.
- Bordes redondeados.
- Contador centrado.
- Siempre visible.
- Movimiento mediante arrastre.

### DEV-0106: Pruebas automatizadas

Validar:

- Inicio.
- Pausa.
- Continuación.
- Reinicio.
- Finalización.
- Tiempo no negativo.
- Transiciones de estado.

### DEV-0107: Pruebas de visibilidad

Validar:

- Escritorio.
- Navegador.
- PowerPoint en ventana.
- PowerPoint pantalla completa.
- Dos monitores.
- Teams compartiendo pantalla.

Registrar limitaciones.

### Criterios de aceptación

- [ ] TimerService funcional.
- [ ] Estados correctos.
- [ ] Pruebas unitarias aprobadas.
- [ ] Interfaz funcional.
- [ ] Ventana flotante.
- [ ] Visibilidad validada.
- [ ] Sin regresiones.

### Entregable

    v0.1.0

---

# 7. ETAPA 2
## Gestión dinámica del tiempo

Versión:

    v0.2.0

### Objetivo

Permitir ajustes durante la presentación.

### DEV-0201: Agregar tiempo

Método:

    AddFiveMinutes()

Incremento:

    300 segundos

### DEV-0202: Reducir tiempo

Método:

    RemoveFiveMinutes()

Reducción:

    300 segundos

No permitir valores negativos.

### DEV-0203: Actualizar duración

Los ajustes deberán actualizar
la duración total configurada.

Ejemplo:

    Duración inicial: 20 minutos
    Ajuste: +5
    Nueva duración: 25 minutos

Reset utilizará la duración actualizada.

### DEV-0204: Integrar controles

Botones:

    [-5] [+5]

Deben funcionar durante:

- Ready.
- Running.
- Paused.

### DEV-0205: Pruebas

Validar:

- Incrementos.
- Reducciones.
- Límites.
- Ajustes durante ejecución.
- Ajustes durante pausa.
- Reinicio.
- Precisión.

### Criterios de aceptación

- [ ] Incrementos correctos.
- [ ] Reducciones correctas.
- [ ] Límites respetados.
- [ ] Ajustes sin detener contador.
- [ ] Reinicio correcto.
- [ ] Pruebas aprobadas.

### Entregable

    v0.2.0

---

# 8. ETAPA 3
## Alertas e interfaz

Versión:

    v0.3.0

### Objetivo

Incorporar alertas sonoras,
indicadores visuales y modo compacto.

### DEV-0301: AlertService

Implementar evaluación de umbrales.

Umbrales:

    05:00
    02:00

Reglas:

- Una alerta por cruce.
- Evitar duplicados.
- Permitir rearme.
- Priorizar alerta más urgente.

### DEV-0302: AudioService

Recursos:

    bamboo.wav
    bell.wav

Funciones:

- Reproducir sonido.
- Configurar volumen.
- Manejar errores.
- Evitar sonidos simultáneos.

### DEV-0303: Indicadores visuales

Estados:

    Normal
    Warning
    Critical
    Finished

Colores:

    Verde
    Amarillo
    Rojo
    Rojo intermitente

### DEV-0304: Modo compacto

Mostrar únicamente:

    15:00

Los controles aparecerán
al posicionar el mouse.

### DEV-0305: Finalización

Al llegar a cero:

- Detener contador.
- Mostrar 00:00.
- Activar rojo intermitente.
- No reproducir sonido adicional.

### DEV-0306: Pruebas

Validar:

- Alerta cinco minutos.
- Alerta dos minutos.
- Rearme.
- Ajustes atravesando umbrales.
- Pausa.
- Reinicio.
- Finalización.
- Audio no disponible.

### Criterios de aceptación

- [ ] Bambú funcional.
- [ ] Timbre funcional.
- [ ] Sin alertas duplicadas.
- [ ] Rearme correcto.
- [ ] Colores correctos.
- [ ] Modo compacto.
- [ ] Pruebas aprobadas.

### Entregable

    v0.3.0

---

# 9. ETAPA 4
## Integración y publicación

Versión:

    v1.0.0

### Objetivo

Completar la aplicación y publicar
una versión portable estable.

### DEV-0401: Configuración

Implementar SettingsService.

Ubicación:

    %LOCALAPPDATA%\PresentationTimer\settings.json

Guardar:

- Tiempo inicial.
- Posición.
- Monitor.
- Opacidad.
- Volumen.
- Preferencias visuales.

### DEV-0402: Monitores

Implementar:

- Detección.
- Selección.
- Posicionamiento.
- Recuperación de ventana.

### DEV-0403: Transparencia

Permitir configurar opacidad.

Valor predeterminado:

    90 %

### DEV-0404: Manejo de errores

Implementar:

- Captura de errores controlados.
- Recuperación de configuración.
- Gestión de audio no disponible.
- Gestión de monitores desconectados.
- Registro local de errores.

Los registros no deberán contener
información personal ni documentos.

### DEV-0405: Pruebas PowerPoint

Validar:

- Presentación en ventana.
- Pantalla completa.
- Un monitor.
- Dos monitores.
- Vista del moderador.

### DEV-0406: Pruebas Teams

Validar:

- Compartir pantalla completa.
- Compartir monitor externo.
- Cambiar aplicaciones.
- Visibilidad para participante remoto.

### DEV-0407: Publicación

Generar:

    PresentationTimer.exe

Características:

- Self-contained.
- Single-file.
- Windows x64.
- Sin instalador.
- Sin administrador.
- Sin Internet.

### DEV-0408: Pruebas corporativas

Validar:

- Usuario estándar.
- Microsoft Defender.
- Políticas corporativas.
- Ejecución desde carpeta personal.
- Configuración persistente.
- Funcionamiento sin Internet.

No modificar controles de seguridad.

### DEV-0409: Pruebas de regresión

Ejecutar todas las pruebas
de las etapas anteriores.

### DEV-0410: Documentación

Actualizar:

- README.md
- SPECIFICATION.md
- DEVELOPMENT_PLAN.md
- ARCHITECTURE.md
- TEST_PLAN.md
- CHANGELOG.md

### Criterios de aceptación

- [ ] Configuración persistente.
- [ ] Monitores funcionales.
- [ ] Transparencia funcional.
- [ ] Manejo de errores.
- [ ] PowerPoint validado.
- [ ] Teams validado.
- [ ] Ejecutable portable.
- [ ] Sin instalación.
- [ ] Sin administrador.
- [ ] Pruebas corporativas aprobadas.
- [ ] Regresión completa aprobada.

### Entregable

    Presentation Timer v1.0.0

---

# 10. Estrategia de pruebas

## 10.1 Pruebas unitarias

Componentes:

- TimerService.
- AlertService.
- Validaciones.
- Gestión de estados.

## 10.2 Pruebas de integración

Validar:

- TimerService + ViewModel.
- AlertService + AudioService.
- SettingsService + JSON.
- WindowService + MonitorService.

## 10.3 Pruebas funcionales

Validar:

- Contador.
- Controles.
- Alertas.
- Interfaz.
- Ventana flotante.

## 10.4 Pruebas de aceptación

Escenarios reales:

- PowerPoint.
- Teams.
- Dos monitores.
- Usuario estándar.
- Ejecutable portable.

---

# 11. Automatización

Crear scripts de PowerShell.

## build.ps1

Responsabilidad:

- Restaurar dependencias.
- Compilar solución.
- Informar errores.

## test.ps1

Responsabilidad:

- Ejecutar pruebas unitarias.
- Ejecutar pruebas de integración.
- Informar resultados.

## publish.ps1

Responsabilidad:

- Compilar Release.
- Publicar single-file.
- Generar carpeta de distribución.
- Verificar artefactos generados.

Los scripts deberán detenerse
ante errores de compilación o pruebas.

---

# 12. Control de versiones

## Ramas

    main
    develop
    feature/*

## Reglas

main:

Contiene versiones aprobadas.

develop:

Contiene desarrollo integrado.

feature/*:

Contiene funcionalidades individuales.

## Commits

Formato recomendado:

    feat: add countdown engine
    feat: add time controls
    feat: add alert service
    fix: prevent duplicate alerts
    test: add timer tests
    docs: update development plan

## Etiquetas

    v0.1.0
    v0.2.0
    v0.3.0
    v1.0.0

Crear etiquetas únicamente
después de aprobar cada etapa.

---

# 13. Gestión de riesgos

| Riesgo | Impacto | Mitigación |
|---|---|---|
| PowerPoint oculta ventana | Alto | Pruebas Etapa 1 |
| Teams no comparte contador | Alto | Validar pantalla |
| Portabilidad falla | Alto | Pruebas Etapa 0 |
| Desviación temporal | Alto | Stopwatch |
| Alertas duplicadas | Medio | Control de estados |
| Audio falla | Medio | Manejo de errores |
| Monitor desconectado | Medio | Recuperación automática |
| Restricción corporativa | Alto | Validación con IT |
| Regresiones | Alto | Pruebas automatizadas |

---

# 14. Definición de terminado

## Una tarea está terminada cuando:

- [ ] Código implementado.
- [ ] Compilación exitosa.
- [ ] Pruebas aprobadas.
- [ ] Sin errores críticos.
- [ ] Documentación actualizada.
- [ ] Commit registrado.

## Una etapa está terminada cuando:

- [ ] Tareas obligatorias completas.
- [ ] Pruebas automatizadas aprobadas.
- [ ] Pruebas funcionales aprobadas.
- [ ] Regresión aprobada.
- [ ] Versión estable generada.
- [ ] Etiqueta Git creada.
- [ ] Aprobación registrada.

---

# 15. Seguimiento

| Etapa | Versión | Estado |
|---|---|---|
| Preparación | Base | Pendiente |
| Núcleo | v0.1.0 | Pendiente |
| Gestión de tiempo | v0.2.0 | Pendiente |
| Alertas | v0.3.0 | Pendiente |
| Publicación | v1.0.0 | Pendiente |

Estados:

- Pendiente.
- En desarrollo.
- En pruebas.
- Bloqueado.
- Aprobado.

---

# 16. Próximo paso

Iniciar Etapa 0.

Primera actividad:

    DEV-0001

Validar entorno:

    dotnet --info
    dotnet --list-sdks
    git --version

Después:

1. Seleccionar versión .NET.
2. Crear solución.
3. Crear proyectos.
4. Compilar.
5. Generar ejecutable portable.
6. Validar ejecución sin administrador.
7. Crear commit inicial.

No comenzar Etapa 1
hasta aprobar Etapa 0.

---

# 17. Resultado final esperado

Artefacto:

    PresentationTimer.exe

Características:

- Portable.
- Sin instalación.
- Sin administrador.
- Sin conexión a Internet.
- Sin instalación previa de .NET.
- Contador flotante.
- Visible para audiencia.
- Controles ±5 minutos.
- Alertas sonoras.
- Indicadores visuales.
- Configuración persistente.
- Compatible Windows 10/11 x64.

---

**Fin de DEVELOPMENT_PLAN.md v1.1**