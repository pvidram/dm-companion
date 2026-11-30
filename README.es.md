# DM Companion

[English](README.md) · Español

App Android para tablet que ayuda a dirigir partidas de D&D 5e (2024). Funcionalidades:

- Notas de campaña tomadas de un vault de Obsidian.
- Mapa con tokens.
- Combate e iniciativa.
- Glosario (SRD 5.2.1 en español, sin conexión).
- Ambiente sonoro.
- Vista de jugadores en una TV.
- Visor de manuales en PDF con lectura continua.
- Diario de jugadores.
- App de escritorio para Windows y Linux.

Es un proyecto personal: funciona sin conexión, sin cuentas y sin nube. La sincronización del vault entre el PC y la tablet la hace Syncthing, por fuera de la app.

**Estado:** todo lo previsto está hecho: vault de Obsidian (fase 1), mapa con tokens y sistemas de juego (fase 2), combate e iniciativa (fase 3), niebla y vista de jugadores (fase 4), glosario del SRD 5.2.1 en español (fase 5), visor de manuales en PDF (fase 5b) con lectura continua (fase 5c), ambiente sonoro (fase 6), segunda pantalla en una TV (fase 7), diario de jugadores (fase 8) y la versión de PC. Hoy no hay nada pendiente. Las pruebas manuales en la tablet de algunas fases siguen sin hacerse.

Novedades:

- **Lectura continua:** el visor de PDF permite desplazarse por las páginas seguidas.
- **Diario de jugadores:** entradas con imágenes por personaje, recibidas desde «Compartir» de Android, enlace a criaturas del glosario, bitácora común generada y pase de diapositivas en la TV.
- **Paneles redimensionables y ventanas flotantes** con chincheta.
- **Añadir jugador** desde la app.
- **Crear un vault y carpetas** desde la app.
- **Niebla total o de PNJ** y trazado a mano alzada.
- **Calibrar la cuadrícula** dibujando un rectángulo.
- **Mapa de la TV al máximo** en combate.

<!-- SCREENSHOT docs/screenshots/diario.png
     Muestra: el diario de un personaje con una entrada y sus imágenes, junto a la bitácora común.
     Luego sustituye este comentario por: ![Diario de jugadores con una entrada, sus imágenes y la bitácora común](docs/screenshots/diario.png) -->

> Se desarrolló en un repositorio privado y se publica con el historial condensado. Incluye las instrucciones para el agente (`CLAUDE.md` y `.claude/rules/`), porque enseñan cómo se trabaja con IA en el proyecto; los traspasos y las checklists manuales quedan fuera.

## Descarga

Las versiones están en <https://github.com/pvidram/dm-companion/releases/latest>.

- **Windows:** ejecuta el instalador (`dm-companion-<versión>-win-x64-setup.exe`; es por usuario y no pide permisos de administrador) o descomprime el zip portable `dm-companion-<versión>-win-x64.zip` y abre `DMCompanion.exe`. No está firmado, así que la primera vez SmartScreen avisa: «Más información → Ejecutar de todas formas». Necesita Microsoft Edge WebView2 Runtime, que ya traen Windows 11 y Windows 10 actualizado; si falta, la app muestra un aviso con el enlace de descarga.
- **Linux:** descarga `dm-companion-<versión>-x86_64.AppImage`, ejecuta `chmod +x dm-companion-*.AppImage` y ábrelo. Necesita WebKitGTK y libnotify: `sudo apt install libwebkit2gtk-4.1-0 libnotify4` en Debian/Ubuntu, `sudo dnf install webkit2gtk4.1 libnotify` en Fedora.
- **Android (tablet, Android 11 o posterior):** descarga `dm-companion-<versión>-android.apk` y ábrelo en la tablet (permite instalar desde ese origen cuando lo pida). Las versiones siguientes se instalan encima como actualización. Si tenías una copia instalada desde una build local de depuración, la firma no coincide: desinstálala antes. El vault está fuera de la app, así que las notas no se pierden, pero sí las preferencias de la app.

La app se abre en su propia ventana (sin consola ni navegador), recuerda su tamaño y posición y guarda el mapa al cerrarla. Al arrancar comprueba si hay una versión nueva (petición anónima a la API de GitHub, que solo envía un User-Agent genérico) y muestra un aviso con el enlace de descarga. Se puede desactivar con «Buscar versiones nuevas al arrancar» en la pantalla «Diagnóstico del vault».

## Stack

- .NET 10, .NET MAUI y Blazor Hybrid (`net10.0-android`, Android 11 o superior).
- Konva.js para el mapa; YamlDotNet y Markdig para el contenido del vault.
- xUnit, AwesomeAssertions y bUnit para los tests.

## Estructura

| Proyecto | Qué es |
|---|---|
| `src/DmCompanion.Core` | Lógica de dominio en .NET puro: vault, mapas (`Maps/`), sistemas de juego (`GameSystems/`) y combate |
| `src/DmCompanion.Infrastructure` | Acceso al sistema de ficheros del vault y watcher |
| `src/DmCompanion.UI` | Design system: tokens CSS y componentes Razor (página `/styleguide`) |
| `src/DmCompanion.Screens` | Pantallas Razor compartidas entre la app y el DevHost |
| `src/DmCompanion.App` | Aplicación MAUI para Android, que solo contiene la UI y el puente con la plataforma |
| `src/DmCompanion.DevHost` | Host Blazor para probar las pantallas en el navegador, solo para desarrollo ([README](src/DmCompanion.DevHost/README.md)) |
| `src/DmCompanion.Desktop` | App de escritorio para Windows y Linux: Blazor Server en loopback mostrado en una ventana nativa (Photino), empaquetada como instalador, zip portable y AppImage (guía en [docs/guia-version-pc.md](docs/guia-version-pc.md)) |
| `samples/vault-demo` | Vault de ejemplo para los tests y las pruebas manuales (notas, dos mapas, una imagen suelta y la nota de campaña) |

Decisiones clave y su razonamiento (en inglés): [`docs/adr/`](docs/adr/).

## Entorno

Hace falta el SDK de .NET indicado en `global.json` (10.0.100 o posterior de la misma banda). Para compilar la app de Android además se necesita el workload `maui-android`, un JDK y el Android SDK. El DevHost, la versión de PC y los tests no los necesitan; la CI los instala en un trabajo aparte que compila la app.

```bash
# SDK de .NET 10 (WSL o Linux, sin sudo; ajusta la carpeta de instalación)
curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
bash dotnet-install.sh --channel 10.0 --install-dir "$HOME/.dotnet"
export DOTNET_ROOT="$HOME/.dotnet" PATH="$HOME/.dotnet:$PATH"

# Solo para la app de Android
dotnet workload install maui-android
export ANDROID_HOME="$HOME/Android/Sdk" JAVA_HOME=/ruta/a/tu/jdk
dotnet build src/DmCompanion.App -t:InstallAndroidDependencies -f net10.0-android \
  -p:AndroidSdkDirectory="$ANDROID_HOME" -p:JavaSdkDirectory="$JAVA_HOME" \
  -p:AcceptAndroidSDKLicenses=True
```

## Desarrollo

```bash
# Tests
dotnet test tests/DmCompanion.Core.Tests
dotnet test tests/DmCompanion.Infrastructure.Tests
dotnet test tests/DmCompanion.Screens.Tests
dotnet test tests/DmCompanion.DevHost.Tests
dotnet test tests/DmCompanion.UI.Tests
dotnet test tests/DmCompanion.Desktop.Tests
dotnet test tests/DmCompanion.SrdImport.Tests
node --test tests/js/*.test.js   # tests de JS (medición del mapa)

# Pantallas en el navegador: http://localhost:5180
dotnet watch --project src/DmCompanion.DevHost
```

## Glosario

El glosario (botón «Glosario» del menú) trae el SRD 5.2.1 en español dentro de la app, de solo lectura y sin conexión: reglas, estados, criaturas, conjuros, objetos mágicos, equipo y opciones de personaje. Permite buscar en español o en inglés, filtrar, copiar una entrada al vault para editarla, añadir una criatura al mapa como token y mostrar una entrada (menos las criaturas) en la TV. Las notas `rule` y `monster` del vault conviven con el SRD y mandan sobre él.

- **Origen:** texto de [compendio-srd](https://github.com/Ismaelbase/compendio-srd) (MIT), commit `2d61b5dcabe91ab69d5c4a5a41822eb83c2038cc`, carpeta `datos/`, idioma `es`. El contenido del SRD 5.2.1 es de Wizards of the Coast y va bajo licencia CC BY 4.0; la atribución está en [NOTICE.md](NOTICE.md) y en «Acerca de» del Diagnóstico.
- **Paquetes:** JSON embebidos en `src/DmCompanion.Core/Glossary/Packs/`. No llevan HTML: el texto va en spans y solo `GlossaryHtmlRenderer` genera HTML.
- **Regenerarlos:** clonar compendio-srd en ese commit y ejecutar `dotnet run --project tools/DmCompanion.SrdImport -- <carpeta datos> src/DmCompanion.Core/Glossary/Packs`. Los `datos/*.json` de ese commit ya llevan aplicadas las correcciones; el importador no las aplica.

## Manuales

La pestaña «Manuales» del glosario abre los PDF de tus manuales (de solo lectura, sin conexión).

- **Dónde ponerlos:** `manuales/<id del sistema>/` dentro del vault (por ejemplo `manuales/dnd5e/`), en cualquier subcarpeta. Cada vault solo muestra los manuales del sistema de juego activo. El id se compara sin distinguir mayúsculas.
- **Visor:** pdf.js carga el PDF por tramos, así que un manual grande abre rápido. Tiene navegación («Anterior», «Siguiente», ir a una página), zoom, índice del PDF con filtro, búsqueda de texto y marcadores. Recuerda la última página de cada manual.
- **Marcadores:** se guardan junto al PDF, en `<manual>.marcadores.json`; es lo único que la app escribe en el vault y viaja con Syncthing.
- **TV:** «Mostrar en TV» manda la página actual y «Recortar para la TV» manda la zona que arrastres (imagen en memoria, nunca se escribe en el vault). Se queda en la TV aunque cambie el vault; «Volver al mapa» la quita.
- **Spec:** [fase 5b](docs/design/2026-11-16-fase-5b-manuales-pdf-design.md).

## Tablet

### Vincular por Wi-Fi (una vez por equipo)

1. En la tablet, activa las opciones de desarrollador: *Ajustes → Acerca de la tablet* y pulsa 7 veces *Número de compilación*.
2. *Opciones de desarrollador → Depuración inalámbrica*: actívala y entra en *Vincular dispositivo con código de vinculación*. Apunta la IP, el puerto de vinculación y el código.
3. En el equipo, con la tablet en la misma red Wi-Fi:

```bash
adb pair <ip>:<puerto-de-vinculacion>    # pide el código de 6 dígitos
adb connect <ip>:<puerto-de-depuracion>  # el puerto de la pantalla principal de «Depuración inalámbrica», distinto del de vinculación
adb devices                              # debe aparecer la tablet como "device"
```

El puerto de depuración cambia cada vez que se activa la depuración inalámbrica o se reinicia la tablet. En ese caso basta con repetir `adb connect`; no hace falta volver a vincular.

### Compilar e instalar

```bash
# Build de depuración, instalado y arrancado en la tablet conectada
dotnet build src/DmCompanion.App -f net10.0-android -t:Run

# APK de release
dotnet publish src/DmCompanion.App -f net10.0-android -c Release -p:AndroidPackageFormat=apk
adb install -r src/DmCompanion.App/bin/Release/net10.0-android/publish/es.pauvidal.dmcompanion-Signed.apk
```

La build de Release se firma con la clave de `~/.android-keys/` (`dm-companion.keystore`, alias `dmcompanion`, contraseña en `dm-companion.pass` y `dm-companion.keypass`) si existe; la CI la reconstruye desde los secrets `ANDROID_KEYSTORE_BASE64` y `ANDROID_KEYSTORE_PASS`. Esa clave nunca se commitea y hay que guardarla con copia de seguridad: sin ella, ningún APK nuevo actualiza a los publicados. Sin la clave, cada equipo firma los APK con su propia clave de depuración. Si la app ya está instalada desde otro equipo, `adb install -r` falla con `INSTALL_FAILED_UPDATE_INCOMPATIBLE`. Para instalarla, desinstálala antes con `adb uninstall es.pauvidal.dmcompanion`. Las notas no se pierden, porque el vault está fuera de la app, pero sí las preferencias de la app.

### App de escritorio (Windows y Linux)

```bash
scripts/publish-desktop.sh <win-x64|linux-x64> <versión>   # genera en dist/ el zip (Windows) o el AppImage (Linux)
```

El instalador de Windows lo genera la CI con Inno Setup. El workflow `.github/workflows/release.yml` se lanza al subir una etiqueta `v*`: compila instalador, zip, AppImage y APK firmado (con `versionCode` = mayor·10000 + menor·100 + parche) y deja un borrador de release en GitHub. También se puede ejecutar a mano (`workflow_dispatch`) para obtener los paquetes como artefactos, sin release.

`dist/` no se commitea.

**Aviso:** la fase 3 sube el `.state.json` del mapa a la versión 2 y la fase 4 (niebla) a la 3. Una app anterior lo abre en solo lectura, así que conviene actualizar todas las instalaciones (tablet y PC) que compartan vault.

## Documentación

La forma de trabajar está en [CONTRIBUTING.md](CONTRIBUTING.md) (en inglés) y las decisiones de arquitectura, en [docs/adr/](docs/adr/) (en inglés).

Los documentos de diseño (en español) están en [docs/design/](docs/design/):

- Diseño general: [dm-companion](docs/design/2026-11-03-dm-companion-design.md) y [design system](docs/design/2026-11-03-design-system-design.md)
- Fase 2 (mapa): [spec](docs/design/2026-11-12-fase-2-mapa-design.md)
- Fase 3 (combate): [spec](docs/design/2026-11-13-fase-3-combate-design.md)
- Versión de PC: [spec](docs/design/2026-11-13-version-pc-design.md)
- Fase 4 (niebla): [spec](docs/design/2026-11-15-fase-4-niebla-design.md)
- Fase 5 (glosario): [spec](docs/design/2026-11-16-fase-5-glosario-design.md)
- Fase 5b (manuales): [spec](docs/design/2026-11-16-fase-5b-manuales-pdf-design.md)
- Fase 6 (ambiente sonoro): [spec](docs/design/2026-11-15-fase-6-ambiente-sonoro-design.md)
- Fase 7 (segunda pantalla): [spec](docs/design/2026-11-15-fase-7-segunda-pantalla-design.md)
- Fase 5c (lectura continua): [spec](docs/design/2026-11-16-fase-5c-lectura-continua-design.md)
- Fase 8 (diario): [spec](docs/design/2026-11-16-fase-8-diario-design.md)
- Paneles redimensionables: [spec](docs/design/2026-11-22-paneles-redimensionables-design.md)
- TV al máximo: [spec](docs/design/2026-11-22-tv-mapa-maximo-design.md)
- Añadir jugador: [spec](docs/design/2026-11-22-anadir-jugador-design.md)
- Crear vault: [spec](docs/design/2026-11-22-crear-vault-design.md)
- Niebla por tipos y mano alzada: [spec](docs/design/2026-11-22-niebla-tipos-mano-alzada-design.md)
- Calibrar la cuadrícula: [spec](docs/design/2026-11-22-calibrar-cuadricula-design.md)

## Licencias

El código es MIT ([LICENSE](LICENSE)). El contenido del SRD 5.2.1 incluido (`src/DmCompanion.Core/Glossary/Packs/*.json` y derivados) **no** es MIT: va bajo CC BY 4.0 y está modificado (traducción al español de terceros y reformateo a JSON). Los componentes de terceros y la atribución están en [NOTICE.md](NOTICE.md).
