# CovaGame Atomic Designed UI

Atomic Design UI package for Unity.

## Installation

Add this package through the configured Unity scoped registry.

```json
{
  "dependencies": {
    "jp.covagame.atomic-designed-ui": "0.2.0"
  }
}
```

## Components

- `CommonButtonView`
- `CommonLabelView` (`Text` / `TextMeshProUGUI`)
- `CommonIconView`
- `SimpleRadioButtonView`
- `SimpleToggleButtonView`
- `LabelButtonView`
- `IconButtonView`
- `LabeledValueView` (`Text` / `TextMeshProUGUI` prefabs)

The TextMeshPro prefabs use the standard `LiberationSans SDF` asset from TextMesh Pro Essential Resources.
Import the Essential Resources into projects that consume this package if they are not already present.

Ready-to-use prefabs and sprites are provided as the optional `Starter Kit` sample. Import it from the
Package Manager Samples section after installing the package.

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
