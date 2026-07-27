# Data Access Layer Pattern

## 1. Purpose
* Every application needs to store and retrieve data.
In DVLD, all database operations are handled by the Data Access Layer.
This document explains the common pattern used to build Data Access Classes
and the workflow they follow when communicating with the database.

* understanding this pattern makes every Data Access Class easier to read, build and maintain.

### Scope
* This document explains the common workflow shared by all Data Access Classes.
It focuses on how Data Access Classes communicate with the database, resource management,
SQL execution, and data mapping.

* It does not explain Business Rules or User Interface behavior.

> **Key Idea**
>
> Learn the pattern once, then apply it to every Data Access Class.

---
---

## 2. Responsibility

* The Data Access Layer has one responsibility:
Communicating with the database.

* It receives requests from the Business Layer, executes the required database operation, then returns the result.

* It does not make Business Decisions.
It does not validate Business Rules.

* Its responsibility is to execute the requested database operation and return the result to the Business Layer

> **Key Idea**
>
> Keep responsibilities separated.
>
> The Business Layer decides.
>
> The Data Access Layer executes.

---
---

## 3. Architecture Position

* The Data Access Layer sits between the Business Layer and the database.
It receives requests from the Business Layer,communicates with the database,then returns the result.
It does not communicate directly with the Presentation Layer.

> **Key Idea**
>
> Business Layer
>
> ↓
>
> Data Access Layer
>
> ↓
>
> Database

---
---

## 4. Communication Flow

* Every database operation starts from the Business Layer.
The Business Layer sends a request to the Data Access Layer.
The Data Access Layer executes the required database operation.
Finally, the result is returned back to the Business Layer.

* This workflow is the same for every Data Access Class in the system.

> **Key Idea**
>
> Request
>
> ↓
>
> Execute
>
> ↓
>
> Return

---
---

## 5. Common Workflow

* Although Data Access Methods perform different tasks, they all follow the same workflow.

* The SQL statement may change.
The returned data may change.

* But the implementation steps remain the same.
Once this workflow is understood, it can be applied to every Data Access Method in the system.

> **Key Idea**
>
> Different operations.
>
> Same workflow.

### Workflow Overview

1. Create Connection
2. Prepare SQL Command
3. Open Connection
4. Execute SQL
5. Read the Result
6. Close the Connection
7. Return the Result

---
---

### Preparation Phase

## 6. Database Connection

* Every database operation begins by creating a connection.
The connection allows the application to communicate with the database.
Without a valid connection, no database operation can be performed.
Once the operation is finished, the connection should be closed
to release system resources.

> **Key Idea**
>
> Open only when needed.
>
> Close as soon as the work is done.

---
---

## 7. SQL Command

* The SQL Command tells the database .... what operation should be performed.
It may retrieve data, insert new records, update existing records, or delete records.
Each Data Access Method prepares
the SQL command before executing it.

> **Key Idea**
>
> The connection opens the communication.
>
> The SQL Command defines the work.

---
---

## 8. SQL Parameters

* Most SQL Commands need additional values.
These values are passed using SQL Parameters.
Parameters make SQL statements easier to read and help separate the SQL command from the data.
Each parameter represents a specific value required to complete the database operation.

> **Key Idea**
>
> The SQL Command defines the operation.
>
> Parameters provide the required values.

---
---

### Execution Phase

## 9. Opening the Connection

* The connection is opened only after the SQL Command and its Parameters are ready.
Opening the connection starts the communication with the database.
The connection should stay open only for the time needed to complete the operation.

> **Key Idea**
>
> Prepare everything first.
>
> Open the connection last.
---
---

## 10. Command Execution

* After opening the connection, the SQL Command is ready to be executed.
The execution method depends on the expected result of the operation.

* Some operations return records.
Some return a single value.
Others simply report whether the operation was successful.

* Choosing the correct execution method is an important part of every Data Access Method.

> **Key Idea**
>
> Different results
>
> require
>
> different execution methods.
---
---

## 11. ExecuteReader()

* ExecuteReader() is used when the application needs to retrieve data from the database.
It returns the query result as a sequence of records that can be read one by one.
This method is commonly used with SELECT statements.

> **Key Idea**
>
> Need records?
>
> Use ExecuteReader().

---
---

## 12. ExecuteScalar()

* ExecuteScalar() is used when only a single value is needed.
Instead of returning an entire row or table, it returns the first value
from the first row of the result.

* This method is commonly used with aggregate functions such as COUNT, MAX and MIN.

> **Key Idea**
>
> Need one value?
>
> Use ExecuteScalar().

---
---

## 13. ExecuteNonQuery()

* ExecuteNonQuery() is used when the operation does not return data.
It executes the SQL command and returns the number of affected rows.

* This method is commonly used with INSERT, UPDATE and DELETE statements.

> **Key Idea**
>
> No returned data.
>
> Only affected rows.

---
---

## 14. Reading Returned Data

* Some database operations return data.
After executing the SQL Command, the returned data should be read and converted into C# values.
Each value is then stored in the appropriate variable before being returned to the Business Layer.

> **Key Idea**
>
> Read the database values.
>
> Convert them into C# values.

---
---

## 15. Exception Handling

* Database operations may fail for different reasons.

* Exception Handling prevents the application from stopping unexpectedly.
If an error occurs, the method should handle it gracefully and return an appropriate result.

> **Key Idea**
>
> Expect errors.
>
> Handle them safely.

---
---

## 16. Resource Management

* Database resources should be used carefully.

* Connections and Data Readers should remain open only while they are needed.

* Once the operation is completed, all opened resources should be released properly.
This helps keep the application efficient and reliable.

> **Key Idea**
>
> Open late.
>
> Close early.

---
---

## 17. Returning the Result

* Every Data Access Method ends by returning a result to the Business Layer.
The returned value depends on the purpose of the method.
It may return data, a single value, or a success status.

* The returned result should clearly represent the outcome of the database operation.

> **Key Idea**
>
> Return the result
>
> that the Business Layer
>
> actually needs.

---
---

## 18. General Best Practices

- Keep every method focused on one task.

- Open the database connection only when needed.

- Close all resources properly.

- Use SQL Parameters instead of building SQL strings.

- Return only the required result.

- Keep Business Logic outside the Data Access Layer.

- Follow the same workflow in every Data Access Method.

================================================================================
================================================================================

## Summary

* Every Data Access Method may perform a different task.
However, they all follow the same engineering workflow.
Understanding this pattern is more important than memorizing individual methods.

* Once the workflow becomes familiar, building new Data Access Classes becomes much easier.