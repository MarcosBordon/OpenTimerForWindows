# Presentation Timer — Guía paso a paso en VS Code

Guía para construir **Presentation Timer v1.0.0** siguiendo `DEVELOPMENT_PLAN.md v1.1`, etapa por etapa, con el código ya preparado.

---

## 1. Cómo está organizado el paquete

```
PresentationTimer_codigo/
├── GUIA_VSCODE.md          ← esta guía
├── etapa-0_base/           ← scripts, configuración de VS Code y Directory.Build.props
├── etapa-1_v0.1.0/         ← código completo hasta la Etapa 1
├── etapa-2_v0.2.0/         ← código completo hasta la Etapa 2
├── etapa-3_v0.3.0/         ← código completo hasta la Etapa 3
└── etapa-4_v1.0.0/         ← código completo final
```

Cada carpeta es una **foto completa** del proyecto al cierre de esa etapa. En cada etapa se copia la carpeta correspondiente sobre el repositorio, se compila, se prueba y se registra. Git muestra exactamente qué cambió respecto a la etapa anterior.

> **Importante:** el código fue revisado estáticamente, pero no se compiló en este entorno (no hay Windows ni .NET). La primera compilación en su equipo es la validación real. Si aparece algún error, compártame la salida y lo corregimos sobre la etapa en curso.

---

## 2. Preparar el equipo (una sola vez)

### 2.1 Software

| Componente | Versión | Cómo verificar |
|---|---|---|
| Windows | 10 / 11 x64 | `winver` |
| .NET SDK | **10 (LTS)** — soporte hasta noviembre de 2028 | `dotnet --list-sdks` → debe aparecer `10.0.xxx` |
| Git | Cualquier versión reciente | `git --version` |
| VS Code | Reciente | — |

**Versión de .NET elegida (DEV-0002): .NET 10 LTS.** Cumple los criterios del plan: soporte vigente, WPF, publicación single-file y parches de seguridad mensuales. .NET 11 es STS; no se recomienda para este producto.

Si no tiene el SDK 10:

```powershell
winget install Microsoft.DotNet.SDK.10
```

Si la política corporativa no permite instalar con privilegios, solicite el SDK a IT. No modifique controles de seguridad.

### 2.2 Extensiones de VS Code

1. Abra VS Code → `Ctrl+Shift+X`.
2. Instale **C#** (`ms-dotnettools.csharp`).
3. Opcional: **C# Dev Kit** (`ms-dotnettools.csdevkit`). Agrega explorador de soluciones y de pruebas. Para uso comercial en organizaciones grandes, su licencia sigue las condiciones de Visual Studio; valide con IT antes de usarla. Sin C# Dev Kit todo funciona igual desde la terminal.

> VS Code no tiene diseñador visual para XAML; la interfaz se edita como texto. Para esta aplicación es suficiente.

### 2.3 Ubicación del repositorio

Use una carpeta local **fuera de OneDrive** (las carpetas `bin` y `obj` generan muchos cambios de sincronización). Ejemplo: `C:\Dev\PresentationTimer`.

---

## 3. ETAPA 0 — Preparación y portabilidad

Abra VS Code → **Terminal → New Terminal** (PowerShell). Ejecute los bloques en orden.

### DEV-0001 · Validar entorno

```powershell
dotnet --info
dotnet --list-sdks
git --version
```

### DEV-0002 y DEV-0003 · Crear repositorio y fijar .NET 10

```powershell
mkdir C:\Dev\PresentationTimer
cd C:\Dev\PresentationTimer
code .                                   # abre la carpeta en VS Code

git init
git branch -M main

# Fijar el SDK (reemplace 10.0.xxx por la versión exacta que mostró dotnet --list-sdks)
dotnet new globaljson --sdk-version 10.0.xxx --roll-forward latestFeature

dotnet new gitignore
Add-Content .gitignore "`n# Artefactos publicados`nreleases/"
```

Copie a la raíz `SPECIFICATION.md` y `DEVELOPMENT_PLAN.md`. Luego:

```powershell
git add .
git commit -m "docs: add specification and development plan"
git checkout -b develop
```

### DEV-0004 · Crear solución y proyectos

```powershell
dotnet new sln -n PresentationTimer
dotnet new classlib -n PresentationTimer.Core  -o src/PresentationTimer.Core  -f net10.0
dotnet new wpf      -n PresentationTimer.App   -o src/PresentationTimer.App   -f net10.0
dotnet new xunit    -n PresentationTimer.Tests -o tests/PresentationTimer.Tests -f net10.0

dotnet sln add src/PresentationTimer.Core/PresentationTimer.Core.csproj
dotnet sln add src/PresentationTimer.App/PresentationTimer.App.csproj
dotnet sln add tests/PresentationTimer.Tests/PresentationTimer.Tests.csproj
```

> Con .NET 10 la solución se crea como `PresentationTimer.slnx` (nuevo formato). Es lo esperado.

### DEV-0005 · Referencias (sin referencias circulares)

```powershell
dotnet add src/PresentationTimer.App/PresentationTimer.App.csproj reference src/PresentationTimer.Core/PresentationTimer.Core.csproj
dotnet add tests/PresentationTimer.Tests/PresentationTimer.Tests.csproj reference src/PresentationTimer.Core/PresentationTimer.Core.csproj
```

Core no referencia a nadie. App y Tests referencian solo a Core.

### Copiar scripts y configuración de VS Code

Descomprima el paquete (por ejemplo, en Descargas) y ejecute:

```powershell
$pkg = "$env:USERPROFILE\Downloads\PresentationTimer_codigo"
robocopy "$pkg\etapa-0_base" . /E
```

Esto agrega `scripts\build.ps1`, `test.ps1`, `publish.ps1`, `.vscode\` (tareas y depuración con F5) y `Directory.Build.props` (evita archivos `.pdb` en Release).

### DEV-0006 · Primera compilación

```powershell
.\scripts\build.ps1
```

Resultado esperado: `Build succeeded` (o `Compilación correcta`, según el idioma) y el mensaje verde **Compilación exitosa**.

> Si la política de ejecución bloquea los scripts, no la modifique: ejecute directamente `dotnet restore` y `dotnet build`, y consulte a IT.

### DEV-0007 · Primera publicación portable

```powershell
dotnet publish src/PresentationTimer.App/PresentationTimer.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o releases/portable-test
```

### DEV-0008 · Validar portabilidad

Copie `releases\portable-test\PresentationTimer.exe` a una carpeta personal (por ejemplo, `Escritorio\prueba`) y verifique:

- [ ] Abre con doble clic, **sin** solicitud de administrador.
- [ ] Abre **sin Internet** (desconecte la red).
- [ ] Abre en un equipo **sin .NET** (`dotnet --list-runtimes` vacío o inexistente).
- [ ] No necesita instalador ni archivos adicionales junto al `.exe`.

> **Riesgo a validar con IT:** un ejecutable WPF single-file extrae sus bibliotecas nativas a `%TEMP%\.net` al iniciar. Si AppLocker o Defender bloquean esa carpeta, la aplicación no abrirá. Esta prueba lo detecta temprano.

### Cierre de la Etapa 0

```powershell
git add -A
git commit -m "chore: create solution, projects and build scripts"
```

Tras la aprobación: `git checkout main; git merge --no-ff develop; git checkout develop`.

---

## 4. Rutina que se repite en las Etapas 1 a 4

```powershell
# 1. Rama de la etapa
git checkout develop
git checkout -b feature/<nombre-etapa>

# 2. Copiar el código de la etapa (sobrescribe los archivos modificados)
robocopy "$pkg\<carpeta-etapa>" . /E

# 3. Compilar y probar
.\scripts\build.ps1
.\scripts\test.ps1

# 4. Ejecutar la aplicación: F5 en VS Code (o dotnet run --project src/PresentationTimer.App)

# 5. Revisar los cambios en el panel Source Control (Ctrl+Shift+G) y registrar
git add -A
git commit -m "<mensaje de la etapa>"
git checkout develop
git merge --no-ff feature/<nombre-etapa>

# 6. Solo después de la aprobación: publicar en main y etiquetar
git checkout main
git merge --no-ff develop
git tag -a v<versión> -m "Presentation Timer v<versión>"
git checkout develop
```

`$pkg` es la ruta del paquete definida en la Etapa 0. Si abre una nueva terminal, vuelva a definirla.

---

## 5. ETAPA 1 — Núcleo del temporizador (v0.1.0)

**Rama:** `feature/etapa-1-nucleo` · **Carpeta:** `etapa-1_v0.1.0` · **Commit:** `feat: add countdown engine`

Antes de copiar, elimine los archivos de ejemplo de las plantillas:

```powershell
Remove-Item src/PresentationTimer.App/MainWindow.xaml, src/PresentationTimer.App/MainWindow.xaml.cs
Remove-Item src/PresentationTimer.Core/Class1.cs
Remove-Item tests/PresentationTimer.Tests/UnitTest1.cs
```

### Qué incluye

| Archivo | Tarea | Descripción |
|---|---|---|
| `Core/Enums/TimerState.cs` | DEV-0101 | Ready, Running, Paused, Finished |
| `Core/Interfaces/ITimeSource.cs` + `Services/StopwatchTimeSource.cs` | DEV-0103 | Reloj basado en Stopwatch, reemplazable en pruebas |
| `Core/Services/TimerService.cs` | DEV-0102/0103 | Start, Pause, Resume, Reset, GetRemainingTime; tiempo restante = duración − transcurrido |
| `Core/Services/TimeFormatter.cs` | — | Formato `mm:ss` |
| `App/ViewModels/MainViewModel.cs` | DEV-0104 | RemainingTime, DisplayTime, CurrentState y los 4 comandos |
| `App/Views/TimerWindow.xaml` | DEV-0105 | Ventana sin barra, oscura, redondeada, arrastrable |
| `App/Services/TopmostService.cs` | DEV-0105 | Reafirma "siempre visible" cada segundo sin robar el foco (mitiga el riesgo de PowerPoint) |
| `App/app.manifest` | — | Ejecución como usuario estándar; nitidez en monitores con distinta escala |
| `Tests/*` | DEV-0106 | 20 pruebas automatizadas |

### Validación

- `.\scripts\test.ps1` → **20 pruebas aprobadas**.
- F5 → aparece el contador **15:00**. Iniciar / Pausar / Continuar / Reiniciar funcionan; clic derecho → Cerrar.

**Pruebas de visibilidad (DEV-0107)** — registre los resultados:

- [ ] Escritorio · [ ] Navegador · [ ] PowerPoint en ventana · [ ] PowerPoint pantalla completa
- [ ] Dos monitores · [ ] Teams compartiendo **pantalla**

> Limitación esperada: si en Teams se comparte **una ventana** (por ejemplo, solo PowerPoint), el contador no se transmite, porque es otra ventana. Para que la audiencia lo vea, se debe compartir la pantalla completa.

**Etiqueta tras aprobación:** `v0.1.0`

---

## 6. ETAPA 2 — Gestión dinámica del tiempo (v0.2.0)

**Rama:** `feature/etapa-2-tiempo` · **Carpeta:** `etapa-2_v0.2.0` · **Commit:** `feat: add time controls`

### Qué cambia

| Archivo | Tarea | Cambio |
|---|---|---|
| `Core/Interfaces/ITimerService.cs` | DEV-0201/0202 | Agrega `AddFiveMinutes()` y `RemoveFiveMinutes()` |
| `Core/Services/TimerService.cs` | DEV-0201/0202/0203 | ±300 s; actualiza la duración total; Reset usa la nueva duración |
| `App/ViewModels/MainViewModel.cs` | DEV-0204 | Comandos activos en Ready, Running y Paused |
| `App/Views/TimerWindow.xaml` | DEV-0204 | Botones `[-5]` y `[+5]` |
| `Tests/TimeAdjustmentTests.cs` | DEV-0205 | 8 pruebas nuevas (incluida la prueba de no desviación) |

### Validación

- `.\scripts\test.ps1` → **28 pruebas aprobadas**.
- Manual: 20:00 → `+5` → 25:00 → Iniciar → `-5` sin que se detenga → Reiniciar vuelve a la duración actualizada.

**Etiqueta tras aprobación:** `v0.2.0`

---

## 7. ETAPA 3 — Alertas e interfaz (v0.3.0)

**Rama:** `feature/etapa-3-alertas` · **Carpeta:** `etapa-3_v0.3.0` · **Commit:** `feat: add alert service`

### Qué cambia

| Archivo | Tarea | Cambio |
|---|---|---|
| `Core/Services/AlertService.cs` | DEV-0301 | Umbrales 05:00 y 02:00; una alerta por cruce, sin duplicados, con rearme y prioridad a la más urgente |
| `Core/Enums/AlertType.cs`, `VisualState.cs`, `SoundCue.cs` | DEV-0301/0303 | Tipos de alerta, estados visuales y sonidos |
| `App/Services/AudioService.cs` | DEV-0302 | Reproduce `bamboo.wav` / `bell.wav` incrustados; volumen; nunca dos sonidos a la vez; nunca falla si no hay audio |
| `App/Resources/Sounds/*.wav` | DEV-0302 | Sonidos originales generados para el proyecto (sin derechos de terceros) |
| `App/Views/TimerWindow.xaml` | DEV-0303/0304/0305 | Verde / amarillo / rojo / rojo intermitente; modo compacto (clic derecho → Modo compacto) |
| `Tests/AlertServiceTests.cs` | DEV-0306 | 14 pruebas nuevas |

### Validación

- `.\scripts\test.ps1` → **42 pruebas aprobadas**.
- Manual (unos 5 minutos): en Ready pulse `-5` (10:00) → Iniciar → `-5` (queda en ~04:59).
  - [ ] Bambú al cruzar 05:00 y texto amarillo.
  - [ ] Timbre al cruzar 02:00 y texto rojo.
  - [ ] En 00:00: se detiene, rojo intermitente y **sin sonido adicional**.
  - [ ] Después del timbre: `+5` y luego `-5` → vuelve a sonar solo el timbre (rearme y prioridad a la alerta más urgente).
  - [ ] Sin dispositivo de audio: la aplicación sigue funcionando.
  - [ ] Modo compacto: solo se ve el contador; los controles aparecen al pasar el mouse.

**Etiqueta tras aprobación:** `v0.3.0`

---

## 8. ETAPA 4 — Integración y publicación (v1.0.0)

**Rama:** `feature/etapa-4-publicacion` · **Carpeta:** `etapa-4_v1.0.0` · **Commit:** `feat: add settings, monitors and error handling`

### Qué cambia

| Archivo | Tarea | Cambio |
|---|---|---|
| `Core/Models/AppSettings.cs` + `Services/SettingsService.cs` | DEV-0401 | `%LOCALAPPDATA%\PresentationTimer\settings.json`: tiempo inicial, posición, monitor, opacidad, volumen y modo compacto. Escritura atómica; si el archivo se daña, guarda una copia `.corrupt` y usa valores predeterminados |
| `App/Services/MonitorService.cs` | DEV-0402 | Detección, selección (clic derecho → Mover a monitor), posicionamiento y recuperación si se desconecta un monitor |
| `App/ViewModels/MainViewModel.cs` + XAML | DEV-0403 | Opacidad configurable, 90 % por defecto; menús de tiempo inicial y volumen |
| `Core/Services/ErrorLogger.cs` + `App.xaml.cs` | DEV-0404 | Captura global de errores; registro en `logs\errors.log` sin rutas ni nombre de usuario |
| `Tests/SettingsServiceTests.cs`, `ErrorLoggerTests.cs` | — | 6 pruebas nuevas |

### Validación automatizada y publicación (DEV-0407 / DEV-0409)

```powershell
.\scripts\test.ps1                      # 48 pruebas aprobadas (regresión completa)
.\scripts\publish.ps1 -Version 1.0.0    # ejecuta pruebas, publica y verifica
```

Resultado: `releases\v1.0.0\PresentationTimer.exe` y `SHA256.txt` con la huella del ejecutable para su distribución controlada.

### Pruebas funcionales y de aceptación

**PowerPoint (DEV-0405):** [ ] en ventana · [ ] pantalla completa · [ ] un monitor · [ ] dos monitores · [ ] vista del moderador

**Teams (DEV-0406):** [ ] compartir pantalla completa · [ ] compartir monitor externo · [ ] cambiar de aplicación · [ ] confirmar con un participante remoto que ve el contador

**Corporativas (DEV-0408):** [ ] usuario estándar · [ ] Microsoft Defender sin alertas · [ ] políticas corporativas · [ ] ejecución desde carpeta personal · [ ] la configuración se conserva al cerrar y abrir · [ ] funciona sin Internet

**Errores (DEV-0404):** [ ] borrar o dañar `settings.json` y abrir → inicia con valores predeterminados · [ ] desconectar el segundo monitor con el contador allí → la ventana vuelve al monitor principal

### Documentación (DEV-0410)

Actualice `README.md` y `CHANGELOG.md` (ya incluidos), y complete `ARCHITECTURE.md` y `TEST_PLAN.md` con los resultados de las pruebas manuales.

**Etiqueta tras aprobación:** `v1.0.0`

---

## 9. Decisiones tomadas donde el plan no define el detalle

Conviene validarlas y, si se aprueban, registrarlas en `SPECIFICATION.md`.

| Tema | Decisión aplicada | Dónde se cambia |
|---|---|---|
| Tiempo inicial | 15:00 (desde la Etapa 4, configurable con clic derecho) | `AppSettings.DefaultInitialMinutes` |
| Límites de duración | Mínimo 01:00 en Ready; máximo 99:59 (formato `mm:ss`) | `TimerService.MinimumDuration / MaximumDuration` |
| `-5` con menos de 5 min restantes en ejecución | El contador llega a 00:00 y finaliza (no hay valores negativos) | `TimerService.Adjust` |
| Cruce de umbral en pausa | No suena en pausa; suena al continuar | `AlertService.Evaluate` |
| Iniciar con menos de 5 o 2 minutos | No suena (no hubo cruce) | `AlertService.Evaluate` |
| Colores | Verde `#4CAF50`, amarillo `#FFC107`, rojo `#F44336` | `TimerWindow.xaml` |
| Volumen predeterminado | 80 % (opciones 100/75/50/25/silencio) | `AppSettings.DefaultVolume` |
| Opacidad permitida | 30 % a 100 % (menú: 100/90/75/60) | `AppSettings.Normalize` |
| Errores no controlados | Se registran y la aplicación continúa, para no interrumpir la presentación | `App.RegisterGlobalErrorHandlers` |
| Pruebas TimerService + ViewModel | Funcionales manuales (el proyecto de pruebas referencia solo Core, según el plan) | — |

---

## 10. Problemas frecuentes

| Síntoma | Causa probable | Acción |
|---|---|---|
| Los proyectos se crean con `net11.0` | Falta `global.json` o se omitió `-f net10.0` | Fije el SDK y cambie `TargetFramework` a `net10.0` / `net10.0-windows` |
| `NETSDK1100` o WPF no compila | Se compila fuera de Windows | Compile en Windows 10/11 |
| F5 no encuentra el programa | Ruta en `.vscode/launch.json` distinta | Verifique `bin\Debug\net10.0-windows\PresentationTimer.dll` |
| El `.exe` no abre en otro equipo | Bloqueo de `%TEMP%\.net` o SmartScreen | Revisar con IT (riesgo "Restricción corporativa" del plan) |
| El contador queda detrás de PowerPoint | PowerPoint reafirma su posición | Ya mitigado con `TopmostService`; registre el caso si persiste |
| No se oyen las alertas | Volumen en silencio o sin dispositivo | Clic derecho → Volumen; revise `logs\errors.log` |
