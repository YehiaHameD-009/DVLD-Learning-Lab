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

The current implementation is:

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

The Helper hides the technical details of loading and rendering the SVG.

The Form only provides:

- The icon name.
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

The Form does not need to know how these steps are performed.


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

The IconHelper can handle both single-color icons and icons that already contain their own colors.

The color is optional:

public static Image Load(string iconName, int size, Color? color = null)

If a color is provided, the Helper applies it:

Closebtn.Image = IconHelper.Load("x-mark.svg", 20, Color.Black);

If no color is provided, the Helper keeps the colors defined inside the SVG:

ColoredIcon.Image = IconHelper.Load("my-colored-icon.svg", 25);

So the same Helper can be used for both cases:

Icon                  Usage
--------------------------------------------------------------
Single-color icon     IconHelper.Load("x-mark.svg", 20, Color.Black)
Pre-colored icon      IconHelper.Load("my-colored-icon.svg", 25)

This gives the caller control over the icon when needed, without forcing a color on every SVG.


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
- Centralized SVG rendering.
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

The IconHelper is a small part of the application, but it demonstrates several important engineering ideas:

When the same supporting work is needed in multiple places, consider putting that work in one reusable Helper.

And an additional lesson discovered during implementation:

When reusable UI components depend on external resources, consider not loading those resources during Design-Time.