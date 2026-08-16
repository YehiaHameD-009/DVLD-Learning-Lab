# Three-Tier Architecture

## 1. Purpose

A software system can become difficult to understand and maintain when all of its responsibilities are placed in the same place.

The DVLD project separates these responsibilities into different tiers. Each tier has a specific role and communicates with the other tiers through a clear structure.

This document explains how the DVLD project is divided into these tiers and how they work together.

---

## 2. The Three Tiers

The DVLD project is organized into three main tiers:

    Presentation Tier
            ↓
    Business Tier
            ↓
    Data Access Tier
            ↓
    Database

Each tier has a specific responsibility and focuses on its own part of the system.

---

## 3. Presentation Tier

The Presentation Tier is the part of the system that interacts directly with the user.

In the DVLD project, this tier contains the Windows Forms and controls used to display information and receive user input.

Its main responsibilities are:

- Displaying information to the user.
- Receiving user input.
- Responding to user actions.
- Calling the appropriate Business Tier operations.

The Presentation Tier should not contain the main business rules or direct database queries.

---

## 4. Business Tier

The Business Tier contains the business logic of the application.

In the DVLD project, this tier contains the Business Classes that represent the main business concepts and handle the operations related to them.

For example:

    Person
    Driver
    Application
    License
    Test

The Business Tier is responsible for:

- Representing business concepts.
- Applying business rules.
- Coordinating business operations.
- Calling the Data Access Tier when data needs to be read or stored.

This keeps the business logic separate from both the user interface and the database operations.

---

## 5. Data Access Tier

The Data Access Tier is responsible for communicating with the database.

In the DVLD project, this tier contains the Data Access Classes that handle operations such as:

- Retrieving data.
- Inserting data.
- Updating data.
- Deleting data.

The Data Access Tier contains the SQL queries and database communication code.

The Business Tier does not need to know how a query is written or how a database connection is created. It only requests the required operation from the Data Access Tier.

---

## 6. How the Layers Work Together

The tiers work together in a specific direction.

For example, when a user performs an operation through a form:

    User
      ↓
    Presentation Tier
      ↓
    Business Tier
      ↓
    Data Access Tier
      ↓
    Database

The request moves downward until the required data operation is performed.

The result then moves back through the tiers:

    Database
      ↓
    Data Access Tier
      ↓
    Business Tier
      ↓
    Presentation Tier
      ↓
    User

Each tier handles its own responsibility instead of allowing one tier to take over the responsibilities of another.

---

## 7. Why Separate the Layers?

Separating the system into tiers makes the project easier to understand and maintain.

For example, if a database query needs to change, the change should normally be handled inside the Data Access Tier without requiring the Business Tier to know the details of that change.

Similarly, changing how information is displayed in a form should normally affect the Presentation Tier without changing the business rules.

The main idea is to keep each responsibility in its appropriate place.

---

## 8. Relationship to the DVLD Project

The three tiers are represented in the project structure as follows:

    DVLD Presentation Tier
            ↓
    DVLD Business Tier
            ↓
    DVLD Data Access Tier

Each tier has its own responsibility, while the tiers work together to provide the complete functionality of the system.

The Presentation Tier handles user interaction, the Business Tier handles business operations, and the Data Access Tier handles communication with the database.

---

## Summary

The DVLD project uses a Three-Tier structure to separate the responsibilities of the application.

The Presentation Tier handles user interaction, the Business Tier handles business logic, and the Data Access Tier handles communication with the database.

Understanding this separation provides the foundation for understanding how the different parts of the project work together.
