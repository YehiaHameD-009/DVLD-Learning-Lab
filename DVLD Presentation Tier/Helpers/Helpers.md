# Helpers

## Overview

A Helper is a class that contains reusable methods for a specific supporting task.

Instead of writing the same supporting code in different places, we can keep it in one Helper and reuse it whenever we need it.

In this project, we created an IconHelper to handle SVG icons used by the Windows Forms application.


---

## Why IconHelper?

While building Forms, we needed to use several SVG icons.

Without a Helper, each Form would have to handle the same steps:

1. Find the icon file.
2. Build its path.
3. Load the SVG.
4. Set its color.
5. Convert it to an Image.
6. Assign it to a control.

Repeating these steps in every Form would make the code unnecessarily repetitive.

So, we moved this work into one class:

IconHelper

Now the Form only needs to request the icon it wants.


---

## The IconHelper

The current implementation is shown below. It resolves the Icons folder relative to the application output directory by moving up two directory levels; this assumes the project’s expected build-folder structure.

```csharp
using Svg;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public static class IconHelper
{
    public static Image Load(string iconName, int size)
    {
        DirectoryInfo baseDirectory =
            new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

        string projectFolder =
            baseDirectory.Parent.Parent.FullName;

        string iconPath = Path.Combine(
            projectFolder,
            "Icons",
            iconName
        );

        SvgDocument svg = SvgDocument.Open(iconPath);
        svg.Color = new SvgColourServer(Color.Black);

        int scale = 4;
        int highResolutionSize = size * scale;

        Image highResolutionImage =
            svg.Draw(highResolutionSize, highResolutionSize);

        Bitmap finalImage = new Bitmap(size, size);

        using (Graphics graphics = Graphics.FromImage(finalImage))
        {
            graphics.Clear(Color.Transparent);
            graphics.CompositingQuality =
                System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            graphics.InterpolationMode =
                System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            graphics.PixelOffsetMode =
                System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            graphics.DrawImage(
                highResolutionImage,
                new Rectangle(0, 0, size, size)
            );
        }

        highResolutionImage.Dispose();
        return finalImage;
    }

    public static void DisableImageScaling(ToolStrip toolStrip)
    {
        foreach (ToolStripItem item in toolStrip.Items)
        {
            item.ImageScaling = ToolStripItemImageScaling.None;

            if (item is ToolStripDropDownItem dropDownItem)
            {
                DisableImageScaling(dropDownItem.DropDown);
            }
        }
    }
}
```

The Helper hides the technical details of loading and rendering the SVG.

The Form only provides:

- The icon name.
- The requested final size.
- The required size.


---

## Using the Helper

The Login Form uses several icons:

Closebtn.Image = IconHelper.Load("x-mark.svg", 20);

UserNameIcon.Image = IconHelper.Load("user-edit.svg", 25);

PasswordIcon.Image = IconHelper.Load("password-user.svg", 25);

LoginIcon.Image = IconHelper.Load("login-2.svg", 20);

The same method can be reused with any icon stored in the Icons folder.


---

## How It Works

When we call:

IconHelper.Load("x-mark.svg", 20);

the Helper performs the following steps:

Icon Name + Requested Size
       ↓
Resolve the Icons folder and SVG path
       ↓
Load the SVG and set its rendering color
       ↓
Render at 4× the requested dimensions
       ↓
Create a transparent Bitmap at the final dimensions
       ↓
Downsample with high-quality Graphics settings
       ↓
Dispose the intermediate high-resolution Image
       ↓
Return the final Image

The Form does not need to know how these steps are performed.


---

## Improving SVG Rendering Quality with Supersampling

During development, the icons looked less sharp than desired at the small sizes used in the WinForms interface. Rendering an SVG directly at its final small dimensions did not produce the visual quality we wanted.

The current implementation uses **supersampling**: it first renders the SVG at a larger size, then scales that image down to the requested final size. The scale factor is currently `4`.

For example, requesting a 20 × 20 icon produces an intermediate 80 × 80 image, which is then downsampled to a final 20 × 20 bitmap.

```csharp
int scale = 4;
int highResolutionSize = size * scale;

Image highResolutionImage =
    svg.Draw(highResolutionSize, highResolutionSize);

Bitmap finalImage = new Bitmap(size, size);
```

The final bitmap is created with a transparent background. During downsampling, the `Graphics` object uses high-quality compositing, bicubic interpolation, smoothing, and pixel-offset settings. These settings help produce a cleaner result when reducing the larger intermediate image.

```csharp
graphics.Clear(Color.Transparent);
graphics.CompositingQuality = CompositingQuality.HighQuality;
graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
graphics.SmoothingMode = SmoothingMode.HighQuality;
graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

graphics.DrawImage(
    highResolutionImage,
    new Rectangle(0, 0, size, size)
);
```

After the final bitmap is created, the intermediate high-resolution image is disposed to release its resources. The returned image is the final-size bitmap.

### Why this helps

- The SVG is rendered at a larger intermediate resolution before being reduced.
- High-quality interpolation is used during downsampling.
- The final image retains a transparent background.
- The caller still requests the icon using the same simple API: `IconHelper.Load(iconName, size)`.

Supersampling improves the raster image produced for the UI, but it does not change the original SVG file. The factor `4` is the value used by the current implementation, not a universal rule for every application.


---

## Handling SVG Color

The Tabler icons used in this project contain:

stroke="currentColor"

In a web environment, currentColor can inherit its color from the surrounding element.

For our WinForms application, we explicitly provide the color:

svg.Color = new SvgColourServer(Color.Black);

This allows the SVG to be rendered correctly by the Svg library.

The original SVG files remain unchanged.


---

## Colored Icons

The current `IconHelper.Load()` method has this signature:

```csharp
public static Image Load(string iconName, int size)
```

It does not currently accept an optional `Color` parameter. The implementation explicitly sets the SVG rendering color to black:

```csharp
svg.Color = new SvgColourServer(Color.Black);
```

Therefore, the current implementation is intended for the single-color icon use shown in this project. Although an SVG file may contain its own color definitions, this helper’s explicit `svg.Color` assignment should not be documented as a general guarantee that all original colors will be preserved. If colored SVG support is needed later, it should be designed and tested as a separate change rather than assumed to exist today.

---

## Design-Time Considerations

The IconHelper works during normal application runtime, but using external SVG files introduces an additional consideration with the WinForms Designer.

The Designer is not only displaying the Form visually.

When a Form contains a custom UserControl, the Designer may create and initialize that control in order to display it.

This means that code inside a control's lifecycle can sometimes execute while the Designer is loading the control.

For example:

WinForms Designer
       ↓
Create UserControl
       ↓
Initialize / Load Control
       ↓
IconHelper.Load(...)
       ↓
SvgDocument.Open(...)
       ↓
Try to access SVG file

This can become a problem when the Designer cannot resolve the external SVG document or its path.


---

## The Problem We Encountered

While building ctrlPersonCardWithFilter, the control contained another UserControl:

ctrlPersonCardWithFilter
        |
        +-- Filter controls
        |
        +-- ctrlPersonCard

The control worked correctly when the application was running.

However, when ctrlPersonCardWithFilter was dragged into another Form, such as FrmFindPerson, the WinForms Designer displayed an error.

The error initially appeared as:

Value of '0' is not valid for 'SelectedIndex'

This made the ComboBox look like the possible source of the problem.

However, changing and testing the ComboBox logic did not solve the problem.

The important discovery came from the Designer Call Stack.

The actual execution path was:

Form.ControlCollection.Add
        ↓
Control.CreateControl
        ↓
ctrlPersonCardWithFilter_Load
        ↓
IconHelper.Load
        ↓
SvgDocument.Open
        ↓
The specified document cannot be found

So the real problem was not the SelectedIndex.

The Designer was reaching the Load event and attempting to load the external SVG file through IconHelper.


---

## Important Debugging Lesson

The first error message is not always the root cause.

In this case:

SelectedIndex = 0

was initially suspected.

But the Call Stack showed that the actual failure occurred inside:

IconHelper.Load(...)

and specifically while the SVG library was trying to open the external document:

SvgDocument.Open(iconPath);

This demonstrates an important debugging approach:

Error Message
      ↓
Don't immediately assume the root cause
      ↓
Trace the execution path
      ↓
Inspect the Call Stack
      ↓
Identify the operation that actually failed


---

## Keeping Icon Loading Out of the Constructor

Runtime resource loading does not need to happen inside the constructor.

The constructor should primarily create and initialize the control:

public ctrlPersonCardWithFilter()
{
    InitializeComponent();
}

The icon loading can be performed during runtime initialization:

private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
{
    cbFilterBy.SelectedIndex = 0;
    txtFilterValue.Focus();

    if (DesignMode)
        return;

    btnFind.Image = IconHelper.Load("Search_Person_30.svg", 25);
    btnAdd.Image = IconHelper.Load("Add_Person_40.svg", 23);
}

The important idea is:

Control Construction
        ↓
InitializeComponent()
        ↓
Design-Time / Runtime
        ↓
Runtime only
        ↓
Load external SVG resources

The Designer should be able to construct and display the control without requiring the external SVG loading logic to execute.


---

## Why This Matters More for Composite UserControls

A normal Form may directly contain buttons and other standard controls.

A Composite UserControl can contain another custom UserControl:

Form
  ↓
ctrlPersonCardWithFilter
  ↓
ctrlPersonCard

The Designer therefore has more controls to create and initialize.

This makes design-time behavior more important when custom controls contain:

- External files.
- Runtime-only resources.
- Database access.
- Network calls.
- File system operations.
- Other runtime-dependent initialization.

A useful rule is:

A UserControl should be safe for the WinForms Designer to create without depending on runtime-only resources.


---

## Controlling Image Scaling in ToolStrip Menus

Improving the rendered bitmap and controlling how WinForms displays that bitmap are two different responsibilities. `IconHelper.Load()` prepares an image at the requested dimensions. A `ToolStrip` item can still scale that image according to its own `ImageScaling` setting.

During the recent UI work, the icons appeared at an undesired size because ToolStrip image scaling was being applied. The helper now includes a separate method to disable that behavior for a `ToolStrip` and its nested drop-down menus:

```csharp
public static void DisableImageScaling(ToolStrip toolStrip)
{
    foreach (ToolStripItem item in toolStrip.Items)
    {
        item.ImageScaling = ToolStripItemImageScaling.None;

        if (item is ToolStripDropDownItem dropDownItem)
        {
            DisableImageScaling(dropDownItem.DropDown);
        }
    }
}
```

The method sets each item’s `ImageScaling` to `None`. When an item contains a nested drop-down, it calls itself on that drop-down, so the same setting is applied recursively throughout the menu hierarchy.

Use this method for the relevant ToolStrip menu during UI initialization. It is not part of SVG rendering itself: it controls how ToolStrip items display images that have already been loaded.

**Responsibility split:**

- `Load(iconName, size)`: loads the SVG and returns a final-size raster image with the current rendering-quality process.
- `DisableImageScaling(toolStrip)`: prevents ToolStrip items and nested drop-down items from resizing their assigned images automatically.
- The Form or UserControl: decides where the images are assigned and when these helper methods are called.


---

## Why We Kept IconHelper

The Designer issue does not mean that the IconHelper design is wrong.

The original purpose of the Helper remains valid:

Forms
  |
  +-- Form 1
  +-- Form 2
  +-- Form 3
  +-- UserControls
          |
          ↓
      IconHelper
          |
          ↓
      SVG Loading

The Helper still provides:

- Reusable SVG loading logic.
- Centralized path handling.
- Centralized SVG rendering, including the current supersampling/downsampling process.
- A reusable method to disable automatic image scaling in ToolStrip menus and nested drop-downs.
- Less repeated code inside Forms.
- A consistent way to request icons.

The problem was related to when the icon loading was performed, not to the basic idea of centralizing the logic.


---

## Why Is This Better?

Without IconHelper, each Form would need to contain the SVG loading logic.

Form 1 ──┐
Form 2 ──┤
Form 3 ──┤── SVG Loading Logic
Form 4 ──┘

This would lead to repeated code.

With IconHelper:

               IconHelper
              /    |    \
             /     |     \
         Form 1  Form 2  Form 3

The SVG-related logic exists in one place and can be reused by different Forms.


---

## Reusability

We do not create a separate method for every icon.

Instead, we use one method:

IconHelper.Load(string iconName, int size)

Different icons can be loaded using the same method:

IconHelper.Load("x-mark.svg", 20);

IconHelper.Load("user-edit.svg", 25);

IconHelper.Load("search.svg", 18);

IconHelper.Load("edit.svg", 24);

The method is reusable because the icon name and size are provided as parameters.

Note: IconHelper.Load() is a normal method, not a C# Generic Method.


---

## Project Structure

The current structure is:

DVLD Presentation Tier
|
+-- Helpers
|   +-- IconHelper.cs
|   +-- Helpers.md
|
+-- Icons
|   +-- x-mark.svg
|   +-- user-edit.svg
|   +-- password-user.svg
|   +-- login-2.svg
|
+-- Login
    +-- FrmLogin.cs

Each part has a clear role:

Part                  Responsibility
------------------------------------------------
Icons                 Stores the SVG files
IconHelper.cs         Loads and prepares the icons
Forms                 Uses the icons in the UI
Helpers.md            Documents the Helper concept and implementation


---

## What We Learned

This implementation introduced the idea of a Helper class through a real example.

The main lessons are:

- Reuse common supporting logic.
- Keep repeated code in one place.
- Keep Forms focused on the UI instead of SVG handling.
- Use parameters to make methods reusable.
- Use application-relative paths instead of fixed computer paths.
- Keep external assets organized separately from the Forms.
- Understand the difference between Runtime execution and Design-Time execution.
- Do not assume that the first error message represents the root cause.
- Use the Call Stack to trace the actual failing operation.
- Be careful when runtime-dependent code is executed by the WinForms Designer.
- Keep Composite UserControls safe for design-time creation.
- Render SVGs at a larger intermediate resolution and downsample when improved small-icon clarity is needed.
- Distinguish image-rendering quality from WinForms ToolStrip image-scaling behavior.
- Dispose of the intermediate high-resolution image after producing the final bitmap.
- Apply ToolStrip image-scaling settings recursively when menus contain nested drop-downs.

The IconHelper is a small part of the application, but it demonstrates several important engineering ideas:

When the same supporting work is needed in multiple places, consider putting that work in one reusable Helper.

And an additional lesson discovered during implementation:

When reusable UI components depend on external resources, consider not loading those resources during Design-Time.

The icon-rendering update also reinforced that visual quality depends on both how an image is rendered and how the UI control subsequently displays it. Keep those responsibilities separate and document each at the layer where it belongs.