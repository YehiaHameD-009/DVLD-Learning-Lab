# Helpers

## Overview

A **Helper** is a class that contains reusable methods for a specific supporting task.

Instead of writing the same supporting code in different places, we can keep it in one Helper and reuse it whenever we need it.

In this project, we created an `IconHelper` to handle SVG icons used by the Windows Forms application.

---

## Why IconHelper?

While building Form, we needed to use several SVG icons.

Without a Helper, each Form would have to handle the same steps:

1. Find the icon file.
2. Build its path.
3. Load the SVG.
4. Set its color.
5. Convert it to an `Image`.
6. Assign it to a control.

Repeating these steps in every Form would make the code unnecessarily repetitive.

So, we moved this work into one class:

`IconHelper`

Now the Form only needs to request the icon it wants.

---

## The IconHelper

The current implementation is:

```csharp
using System;
using System.Drawing;
using System.IO;
using Svg;

public static class IconHelper
{
    public static Image Load(string iconName, int size)
    {
        string iconPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Icons",
            iconName
        );

        SvgDocument svg = SvgDocument.Open(iconPath);

        svg.Color = new SvgColourServer(Color.Black);

        return svg.Draw(size, size);
    }
}
```

The Helper hides the technical details of loading and rendering the SVG.

The Form only provides:

- The icon name.
- The required size.

---

## Using the Helper

The Login Form uses several icons:

```csharp
Closebtn.Image = IconHelper.Load("x-mark.svg", 20);

UserNameIcon.Image = IconHelper.Load("user-edit.svg", 25);

PasswordIcon.Image = IconHelper.Load("password-user.svg", 25);

LoginIcon.Image = IconHelper.Load("login-2.svg", 20);
```

The same method can be reused with any icon stored in the `Icons` folder.

---

## How It Works

When we call:

```csharp
IconHelper.Load("x-mark.svg", 20);
```

the Helper performs the following steps:

```text
Icon Name + Size
       ↓
Find the SVG file
       ↓
Load the SVG
       ↓
Set its color
       ↓
Render it at the requested size
       ↓
Return Image
```

The Form does not need to know how these steps are performed.

---

## Handling SVG Color

The Tabler icons used in this project contain:

```xml
stroke="currentColor"
```

In a web environment, `currentColor` can inherit its color from the surrounding element.

For our WinForms application, we explicitly provide the color:

```csharp
svg.Color = new SvgColourServer(Color.Black);
```

This allows the SVG to be rendered correctly by the `Svg` library.

The original SVG files remain unchanged.

---

## Colored Icons

The `IconHelper` can handle both single-color icons and icons that already contain their own colors.

The color is optional:

```csharp
public static Image Load(string iconName, int size, Color? color = null)
```

If a color is provided, the Helper applies it:

```csharp
Closebtn.Image = IconHelper.Load("x-mark.svg", 20, Color.Black);
```

If no color is provided, the Helper keeps the colors defined inside the SVG:

```csharp
ColoredIcon.Image = IconHelper.Load("my-colored-icon.svg", 25);
```

So the same Helper can be used for both cases:

| Icon | Usage |
|---|---|
| Single-color icon | `IconHelper.Load("x-mark.svg", 20, Color.Black)` |
| Pre-colored icon | `IconHelper.Load("my-colored-icon.svg", 25)` |

This gives the caller control over the icon when needed, without forcing a color on every SVG.

---

## Why Is This Better?

Without `IconHelper`, each Form would need to contain the SVG loading logic.

```text
Form 1 ──┐
Form 2 ──┤
Form 3 ──┤── SVG Loading Logic
Form 4 ──┘
```

This would lead to repeated code.

With `IconHelper`:

```text
              IconHelper
             /    |    \
            /     |     \
        Form 1  Form 2  Form 3
```

The SVG-related logic exists in one place and can be reused by different Forms.

---

## Reusability

We do not create a separate method for every icon.

Instead, we use one method:

```csharp
IconHelper.Load(string iconName, int size)
```

Different icons can be loaded using the same method:

```csharp
IconHelper.Load("x-mark.svg", 20);

IconHelper.Load("user-edit.svg", 25);

IconHelper.Load("search.svg", 18);

IconHelper.Load("edit.svg", 24);
```

The method is reusable because the icon name and size are provided as parameters.

> **Note:** `IconHelper.Load()` is a normal method, not a C# Generic Method.

---

## Project Structure

The current structure is:

```text
DVLD Presentation Tier
│
├── Helpers
│   ├── IconHelper.cs
│   └── Helpers.md
│
├── Icons
│   ├── x-mark.svg
│   ├── user-edit.svg
│   ├── password-user.svg
│   └── login-2.svg
│
└── Login
    └── FrmLogin.cs
```

Each part has a clear role:

| Part | Responsibility |
|---|---|
| `Icons` | Stores the SVG files |
| `IconHelper.cs` | Loads and prepares the icons |
| `Forms` | Uses the icons in the UI |
| `Helpers.md` | Documents the Helper concept and implementation |

---

## What We Learned

This implementation introduced the idea of a **Helper class** through a real example.

The main lessons are:

- Reuse common supporting logic.
- Keep repeated code in one place.
- Keep Forms focused on the UI instead of SVG handling.
- Use parameters to make methods reusable.
- Use application-relative paths instead of fixed computer paths.
- Keep external assets organized separately from the Forms.

The `IconHelper` is a small part of the application, but it demonstrates an important idea:

> **When the same supporting work is needed in multiple places, consider putting that work in one reusable Helper.**
