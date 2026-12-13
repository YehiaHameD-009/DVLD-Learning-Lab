Version 1.0
Status: Approved


# Business Entity Pattern

## 1. Purpose
The purpose of this document is to define the common engineering pattern used to build Business Classes within
the Business Layer of the DVLD system.
Rather than documenting a specific class, this document describes the architectural principles, responsibilities,
and design decisions that every Business Class should follow.
The Person class serves as the first practical implementation of this pattern,
demonstrating how these concepts are applied in practice and reused throughout the entire system.

### Scope
This document focuses on the architectural design of Business Classes.
It does not document implementation details, SQL syntax, or user interface behavior.

> **Key Idea**
>
> Business Classes should follow a consistent engineering pattern to ensure maintainability, readability,
and scalability across the system.

---
---

## 2. Entity Responsibility
A Business Class is responsible for representing a real-world concept inside the system.
It encapsulates the object's state and exposes the business behavior related to that concept.
Rather than allowing different parts of the application to communicate directly with the database, 
the Business Class acts as the single gateway through which all business operations are performed.
For example, the Person class is responsible for managing every operation related to a person,
including creation, retrieval, update, deletion, existence checking, and data retrieval for presentation purposes.
This creates a clear separation between business logic and data persistence.

> **Key Idea**
>
> Every Business Class owns the business responsibility of a single concept in the system and acts as the only entry point 
for operations related to that concept.

---
---

## 3. Architecture Overview
The Business Layer is positioned between the Presentation Layer and the Data Access Layer.
Business Classes act as the central communication point through which all business operations related to a specific concept 
are performed.
The Presentation Layer never communicates directly with the database. Instead, every request passes through the Business Layer,
which coordinates the required business behavior and delegates data persistence to the Data Access Layer.

+----------------------+
|  Presentation Layer  |
+----------------------+
           |
           v
+----------------------+
|    Business Layer    |
|   (Business Class)   |
+----------------------+
           |
           v
+----------------------+
|  Data Access Layer   |
+----------------------+
           |
           v
+----------------------+
|      Database        |
+----------------------+

### Communication Flow
- The Presentation Layer interacts only with the Business Layer.
- The Business Layer contains the business behavior and coordinates the required operation.
- The Data Access Layer is responsible only for communicating with the database.
- The Database stores and retrieves the application's persistent data.

> **Key Idea**
>
> Every layer communicates only with the layer directly below it, creating a clear separation of responsibilities 
and reducing coupling across the system.

---
---

## 4. Object Lifecycle
A Business Layer does not always represent an existing record in the database.
When a new object is created, it starts in the **AddNew** state, indicating that it exists only in memory and has not yet been
persisted.
After calling `Save()`, the object is successfully stored in the database, receives its permanent identity,
and transitions to the **Update** state.
From that point forward, any subsequent call to `Save()` updates the existing record instead of creating a new one.

          New Object
               │
               ▼
      Mode = AddNew
               │
               ▼
            Save()
               │
               ▼
    Record Inserted into Database
               │
               ▼
      Mode = Update
               │
               ▼
      Save() Updates Record

### Why This Matters
Managing the object's lifecycle allows the Business Layer to decide the appropriate operation without requiring the caller to know
whether the object should be inserted or updated.

> **Key Idea**

> The object's current state determines its behavior. The caller simply invokes `Save()`, 
while the Business Layer decides whether to insert a new record or update an existing one.

---
---

## 5. CRUD Pattern
Every Business Class follows a consistent CRUD pattern that provides a unified interface for managing its corresponding data.
Rather than exposing SQL operations directly, each Business Class encapsulates the required business operations and delegates data
persistence to the Data Access Layer.
The common CRUD interface typically includes:

- Find()
- Save()
- Delete()
- IsExist()
- GetAll()

This consistent design allows every Business Class in the system to be understood and used in the same way regardless of the entity
it represents.

> **Key Idea**
>
> Every Business Class should expose a predictable set of operations, making the Business Layer consistent, reusable,
and easier to maintain.

### Design Note
Methods that operate on a specific object are implemented as instance methods (e.g., Save()).
Methods that perform lookups or utility operations without requiring an existing object are implemented as static methods.

---
---

## 6. Layer Responsibilities
Each layer in the application has a clearly defined responsibility.
Following these responsibilities keeps the architecture organized, maintainable, and easy to extend.

### Presentation Layer
Responsible for interacting with the user.
It collects input, displays output, and delegates business operations to the Business Layer without containing business rules or
database code.

### Presentation Layer Doesn't Do (Explicit Boundaries)
- Does not contain business rules.
- Does not communicate directly with the database.

---

### Business Layer
Responsible for implementing the business behavior of the application.
It represents business concepts through Business Classes, coordinates operations, manages object state, and delegates data 
persistence to the Data Access Layer.

### Business Layer Doesn't Do ( Explicit Boundaries )
- Does not write SQL.
- Does not communicate directly with the user interface.

---

### Data Access Layer
Responsible only for communicating with the database.
It executes SQL commands, retrieves data, persists changes, and returns the required information to the Business Layer without
containing business rules.

### Data Access Layer Doesn't Do ( Explicit Boundaries )
- Does not contain business rules.
- Does not make business decisions.

---

### Database
Responsible for storing the application's persistent data and enforcing database constraints.

### Database Doesn't Do (Explicit Boundaries)
- Does not contain application business logic.
- Does not interact directly with the user interface.

> **Key Idea**
>
> Every layer should focus only on its own responsibility. This separation makes the application easier to understand,
maintain, and evolve.

---
---

## 7. Data Flow
Business operations move data between the application and the database through a well-defined flow.
The direction of the data depends on the operation being performed.

### Save Flow
When saving an object, the data flows from the application to the database.
The Business Layer decides whether the object should be inserted or updated, then delegates the persistence operation to the 
Data Access Layer.

```
Object
   │
   ▼
Business Layer
   │
   ▼
Data Access Layer
   │
   ▼
Database
```

---

### Find Flow
When retrieving an object, the data flows in the opposite direction.
The Data Access Layer retrieves the required data from the database, 
and the Business Layer reconstructs the corresponding Business Class before returning it to the Presentation Layer.

```
Database
   │
   ▼
Data Access Layer
   │
   ▼
Business Layer
   │
   ▼
Object
```

---

### Design Observation
Although **Save()** and **Find()** perform different operations, they follow the same architectural path in opposite directions.
One transfers data **to** the database.
The other reconstructs an object **from** the database.

> **Key Idea**
>
> Save() and Find() represent opposite data flows while preserving the same architectural boundaries between layers.

---
---

## 8. Engineering Patterns
During the implementation of the first Business Class, several reusable engineering patterns emerged.
These patterns are not specific to the Person class; they represent design principles intended to be reused across every 
Business Class in the system.

### 1. Responsibility First
Always define the responsibility of the class or method before writing any code.
Implementation should always follow responsibility, not the opposite.

---

### 2. Separation of Concerns
Each layer focuses only on its own responsibility.
Business rules belong to the Business Layer.
SQL belongs to the Data Access Layer.
User interaction belongs to the Presentation Layer.

---

### 3. Delegation
The Business Layer delegates all persistence operations to the Data Access Layer instead of interacting directly with the database.

---

### 4. Object State
A Business Class manages the lifecycle of its objects by tracking their current state (e.g., AddNew or Update).
The object's state determines the operation performed by Save().

---

### 5. Predictable CRUD Interface
Every Business Class exposes a consistent set of operations such as:

- Save()
- Find()
- Delete()
- IsExist()
- GetAll()

This consistency makes every Business Class easier to understand and use.

---

### 6. Retrieve Only What You Need
Each method should return only the information required by its caller.

Examples:

- IsExist() returns a bool.
- Find() returns a complete Business Object.
- GetAll() returns a DataTable for presentation.

---

### 7. Consistent Architecture
Every request follows the same architectural path.

Presentation Layer
        ↓
Business Layer
        ↓
Data Access Layer
        ↓
Database

No layer should bypass this communication flow.

---

### 8. Explicit Boundaries
Every layer has responsibilities.
Every layer also has limitations.
Knowing what a layer should NOT do is as important as knowing what it should do.

---

> **Key Idea**
>
> Engineering patterns should be learned once and reused everywhere.
> The goal is not to memorize code, but to build a repeatable way of thinking.

---

> **Engineering is not about writing more code.**
>
> **It is about building reusable ways of thinking.**

---
---

## 9. Engineering Takeaways
The implementation of the first Business Class was not intended to teach CRUD operations only.
Its primary purpose was to establish a reusable engineering pattern for building every Business Class in the system.
The following principles summarize the most important lessons learned:

- Think about responsibility before implementation.
- Separate business behavior from data persistence.
- Keep every layer focused on its own responsibility.
- Let Business Classes coordinate operations instead of writing SQL.
- Design Business Classes with a predictable and consistent interface.
- Build reusable patterns instead of isolated solutions.
- Document engineering decisions, not implementation details.

The knowledge gained from implementing the Person class forms the foundation for every future Business Class in the system.
Future classes such as Driver, License, User, and Application should follow the same engineering principles while implementing 
their own business rules.

> **Final Thought**
>
> Learn the pattern once.
>
> Reuse it everywhere.
