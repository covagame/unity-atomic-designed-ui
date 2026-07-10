# Atomic Designed UI

Atomic Design UI package for Unity.

## Development

Open `Dev-atomic-designed-ui` as a Unity project.

The package source is placed in `package/`. The Unity project references it through a symbolic link:

```text
Dev-atomic-designed-ui/Assets/Atomic-Designed-UI/package -> ../../../package
```

Samples are placed in `package/Samples~` so Unity Package Manager treats them as package samples. For development, `Dev-atomic-designed-ui/Assets/Atomic-Designed-UI/Samples` links to that folder.

## Components

- `CommonButtonView`
- `CommonLabelView`
- `CommonIconView`
- `CommonToggleView`
- `LabelButtonView`
- `IconButtonView`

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
+-- Runtime/Atoms
+-- Runtime/Core
+-- Runtime/Molecules
+-- Runtime/Prefabs
+-- Runtime/Covagame.AtomicDesignedUI.asmdef
+-- Samples~
+-- package.json
+-- README.md
+-- CHANGELOG.md
```
