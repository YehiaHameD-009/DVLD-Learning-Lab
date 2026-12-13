Version 1.0
Status: Approved


# Presentation Layer Pattern

## 1. Purpose

The Presentation Layer is where users interact with the system.

Its Forms and User Controls display information, receive user input, and carry user requests to the Business Layer. Understanding how these parts work together makes it easier to organize screens around clear responsibilities and real system workflows.

### Scope

This document focuses on the common design pattern used to build the Presentation Layer in Windows Forms applications.

It explains how Forms and User Controls divide interface responsibilities, communicate with each other, and present the results of Business Layer operations.

It does not explain database operations or define the business rules themselves.

> **Key Idea**
>
> Build the interface around the user's task, then let each layer handle its own responsibility.

---
---

## 2. Architecture Position

The user begins an operation through a screen. The screen receives the user's action and sends the required request to the Business Layer.

The Business Layer applies the business behavior and returns the result. The Presentation Layer then uses that result to update the screen and guide the user to the next step.

```
User
  ↓
Form or User Control
  ↓
Business Layer
  ↓
Data Access Layer
  ↓
Database
```

The result returns through the same path until it reaches the user.

> **Key Idea**
>
> The Presentation Layer starts the interaction and presents the result.
>
> The Business Layer owns the business behavior.

---
---

## 3. Forms and User Controls

A Form represents a screen or a task that the user can open. It can contain fields, buttons, tables, links, and other controls.

A User Control packages an interface part that may be useful in more than one screen. For example, the person card displays one person's information, while the person filter combines searching for a person with displaying the selected person's card.

A Form that needs a person can host the combined control and continue its own task after the person is selected. The Form organizes the task, while the User Control keeps its reusable interaction together.

> **Key Idea**
>
> Forms organize screens and tasks.
>
> User Controls package reusable parts of the interface.

---
---

## 4. Communication Between Interface Parts

A host Form needs a way to provide information to its controls and receive the result of their work.

A Form can pass an ID through a constructor or a method. A control can expose a selected object through a property or raise an event when the user makes a selection.

For example, a license filter can report the selected license to its host Form. The Form can then show the information needed for its operation and enable the next action.

This keeps the control focused on finding and presenting a license, while the Form decides what the selected license means for its task.

> **Key Idea**
>
> Use clear properties, methods, and events to pass only the information each interface part needs.

---
---

## 5. Common User Interaction Flow

Although screens perform different tasks, they follow a familiar interaction flow:

1. Prepare the screen and load the information it needs.
2. Receive input or a selection from the user.
3. Ask the Business Layer to perform the requested operation.
4. Present the result to the user.
5. Refresh or update the screen when the operation changes displayed information.

A list screen may load and filter records. An edit screen may load one object, accept changes, and save it. The steps vary with the task, but the screen always presents the operation and its result to the user.

> **Key Idea**
>
> Different screens perform different tasks.
>
> Each screen carries its own interaction from input to result.

---
---

## 6. Organizing Screens Around a Workflow

The responsibility of each screen follows the task the user needs to complete.

Consider a person applying for a first local driving license. The application Form selects the person and collects the information for the requested service. The request is saved through the Business Layer.

The later steps use their own screens. Test appointments are scheduled separately from taking a test. Taking the test records a result for an appointment. After the required tests are passed, another operation issues the license.

The interface connects these steps in the order required by the workflow, while keeping each operation in the screen responsible for it.

The same idea appears in license detention. A list screen helps the user find a detained license and open its release operation. The release screen handles its own application flow and presents the resulting Application ID.

> **Key Idea**
>
> Connect screens through the user's workflow.
>
> Keep separate business operations in their own steps.

---
---

## 7. Lists, Details, and Navigation

A list Form helps the user find and select a record. It can load records through the Business Layer, display them in a table, filter them, and open a related details or operation screen.

A details screen or control focuses on the selected record. It does not need to take responsibility for the list that led the user there.

After an operation finishes, the list can reload its data. For example, the detained licenses list reloads after the release screen closes so the displayed record reflects its updated state.

> **Key Idea**
>
> A list helps the user find and navigate to a record.
>
> The selected operation handles what happens to that record.

---
---

## 8. Presenting Business Rules

The interface guides the user through the available actions. It can enable or disable a button based on the current state, ask the user to confirm an operation, and display a message or generated ID after the operation.

These interface responses make the workflow easier to follow. The Business Layer still applies the rules that determine whether the operation can be completed.

> **Key Idea**
>
> The interface guides the user.
>
> The Business Layer applies the business rules.

---
---

## 9. Designer and Form Code

In Windows Forms, the Designer file describes the visual structure of a Form or User Control. It creates controls, sets their visual properties, places them on the screen, and connects UI events to methods.

The Form or User Control code responds to those events. It loads information, calls Business Layer methods, coordinates hosted controls, and presents the result.

Keeping these roles clear makes it easier to understand how a screen is built and how it responds to the user.

---
---

## 10. Engineering Patterns

The Presentation Layer examples in DVLD show several patterns that can be reused in other Windows Forms applications:

### 1. Responsibility First

Decide what task a Form or User Control owns before building its interface.

### 2. Reusable Interface Parts

Use a User Control when an interface responsibility appears in more than one screen.

### 3. Clear Communication

Let Forms and controls exchange information through clear properties, methods, events, or constructor parameters.

### 4. Workflow-Based Screens

Organize screens around the order of the user's task. Keep separate operations, such as scheduling an appointment and taking a test, as separate steps.

### 5. Layer Boundaries

Send business operations to the Business Layer. Keep SQL and direct database communication outside the Presentation Layer.

### 6. Visible Results

Show the user the result of an operation and refresh the displayed information when needed.

---
---

## Summary

The Presentation Layer turns system operations into screens and interactions that users can follow.

Forms organize tasks. User Controls package reusable interface parts. Together, they receive user input, communicate with the Business Layer, and present each result.

The workflow connects the screens, while clear responsibilities keep each screen focused on its own part.
