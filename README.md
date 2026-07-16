# Atomic Designed UI

Atomic Design UI package for Unity.

## Development

Open `Dev-atomic-designed-ui` as a Unity project.

The package source is placed in `package/`. The Unity project references it through a symbolic link:

```text
Dev-atomic-designed-ui/Assets/Atomic-Designed-UI/package -> ../../../package
```

Prefab and sprite assets are placed in `package/Samples~/StarterKit` so users can import them as the optional
`Starter Kit` sample from Unity Package Manager. For development,
`Dev-atomic-designed-ui/Assets/Atomic-Designed-UI/Samples` links to `package/Samples~`.

## Components

- `CommonButtonView`
- `CommonLabelView` (`Text` / `TextMeshProUGUI`)
- `CommonIconView`
- `SimpleRadioButtonView`
- `SimpleToggleButtonView`
- `LabelButtonView`
- `IconButtonView`
- `LabeledValueView` (`Text` / `TextMeshProUGUI` prefabs)

The development project includes Text Mesh Pro Essential Resources. Projects consuming the package must also
import the Essential Resources before using the TextMeshPro prefabs.

All future non-script runtime assets should be added under `package/Samples~/StarterKit`.

## Setup

Create the symbolic links before opening the development project in Unity.

On Windows, enable Developer Mode first:

```text
Settings > System > For developers > Developer Mode
```

Then run the following commands manually in PowerShell:

```powershell
cd D:\Github\unity-library\Library\unity-atomic-designed-ui\Dev-atomic-designed-ui\Assets
New-Item -ItemType Directory -Path Atomic-Designed-UI
cd Atomic-Designed-UI
New-Item -ItemType SymbolicLink -Path package -Target ..\..\..\package
New-Item -ItemType SymbolicLink -Path Samples -Target ..\..\..\package\Samples~
```

If Developer Mode is disabled, run PowerShell as Administrator.

## Package

```text
package/
+-- Editor
+-- Editor/Covagame.AtomicDesignedUI.Editor.asmdef
+-- Runtime
+-- Runtime/Scripts
+-- Samples~/StarterKit
+-- Samples~/StarterKit/Prefabs
+-- Samples~/StarterKit/Sprites
+-- package.json
+-- README.md
+-- CHANGELOG.md
```
