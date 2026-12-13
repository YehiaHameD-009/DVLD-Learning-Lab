# DVLD System Overview

## 1. Purpose

Before building a software system, we need to understand the problem the system is meant to solve.

The DVLD project represents a real-world licensing system, so understanding its main concepts, responsibilities, and workflows is an important step before looking at its implementation.

This document provides a simple overview of the DVLD system and explains how its main business concepts are connected.

The goal is to build a clear mental model of the system before moving to the software architecture and implementation details.


## 2. What is DVLD?

DVLD stands for **Driver & Vehicle License Department**.

It is a system designed to manage the main operations related to driving licenses and the services provided by the licensing department.

The system handles different types of information and operations, such as people, drivers, applications, tests, driving licenses, and other services related to the licensing process.

Instead of treating these operations as separate actions, the system brings them together into one connected workflow where each part has a specific responsibility.


## 3. What Does the System Manage?

The DVLD system manages several parts of the licensing process. These parts are connected and work together to complete different services provided by the department.

The main areas managed by the system include:

- **People and Drivers** — managing the people who interact with the system and their driver records.
- **Applications** — managing requests made to obtain different licensing services.
- **Tests and Test Appointments** — managing the tests required during the licensing process and their scheduled appointments.
- **Driving Licenses** — managing the licenses issued to drivers and their related operations.
- **International Licenses** — managing international driving licenses issued based on eligible local licenses.
- **License Detention** — managing the process of detaining and releasing licenses when required.
- **System Users** — managing the users who operate the system.


## 4. Main Business Concepts

The system is built around several business concepts that represent the main parts of the licensing process.

Each concept represents something meaningful in the real-world system and has its own role within the overall workflow.

The main concepts include:

### Person
Represents a person whose personal information is stored in the system.

A person can have different roles within the system. For example, the same person can be a driver, a system user, or both.

### Driver
Represents a person who has a driver record in the system.

The driver record is used to manage the licenses and driving-related information associated with that person.

### Application
Represents a request made by a person to obtain a specific service from the licensing department.

An application provides the starting point for many of the system's licensing operations.

### Application Type
Represents the type of service requested through an application.

It allows the system to distinguish between the different services that can be requested.

### License Class
Represents a category of driving license.

Each license class has its own requirements and validity rules, which determine whether a person can obtain that type of license.

### Test
Represents a test that an applicant may need to pass as part of the licensing process.

Different types of tests can be required depending on the service being requested.

### Test Appointment
Represents a scheduled appointment for a specific test.

It connects the applicant's licensing application with the test that is scheduled for them.

### License
Represents a driving license issued to a driver.

The license contains information about the license class, its validity period, and its current status.


### International License
Represents an international driving license issued to an eligible driver based on an existing local driving license.

It provides the driver with an international license while keeping its connection to the local license used for its issuance.


### Detained License
Represents a driving license that has been detained by the system.

It keeps track of the information related to the detention and the later release of the license.


### System User
Represents a person who is authorized to operate the DVLD system and perform system operations.

A system user can perform different operations according to the responsibilities provided by the system.


## 5. How the Main Concepts Are Related

The main business concepts in the DVLD system are connected and work together to complete the different licensing processes.

Understanding these relationships helps us see the system as one connected workflow rather than a collection of separate concepts.

### Person, Driver, and System User
A person represents the basic identity stored in the system.

The same person can have different roles within the system. A person can have a driver record, a system user record, or both.

This allows the system to keep the person's identity separate from the different roles they may have.

### Person and Application
A person can submit applications to request different services from the licensing department.

Each application represents a specific request and is associated with the type of service being requested.

### Application and License Class
When an application is related to a driving license, the license class determines the category of license being requested and the requirements that apply to it.

### Application, Tests, and Test Appointments
Some licensing services require the applicant to complete one or more tests.

The application provides the context for the required tests, while test appointments are used to schedule when those tests will take place.

The results of these tests can determine whether the applicant can continue with the licensing process.

### Driver and License
When the required conditions for a licensing process are satisfied, a license can be issued to the driver.

The license is associated with the driver and belongs to a specific license class.

### Local and International Licenses
An international license is issued to an eligible driver based on an existing local driving license.

This creates a relationship between the international license, the driver, and the local license used for its issuance.

### License Detention
A license may also go through a detention process when required.

The detained license information is associated with the original license and keeps track of the detention and release process.


## 6. A Typical System Workflow

The previous sections introduced the main business concepts and how they are related.

To see how these concepts work together in practice, we can look at a typical licensing workflow.

A first-time local driving license process can be viewed at a high level as follows:

### First-Time Local Driving License
A person starts the process by submitting an application to obtain a local driving license.

The application identifies the requested service and the license class involved in the process.

The applicant then completes the required tests. The test results determine whether the applicant can continue with the licensing process.

Once all required conditions are satisfied, a driver record can be created or identified for the person, and the license can be issued.

After the license is successfully issued, the application can be completed.

At a high level, the process can be viewed as:

Person
↓
Application
↓
License Class
↓
Required Tests
↓
Passed Tests
↓
Driver
↓
License
↓
Completed Application


## 7. From Business Concept to Software

The business concepts described in this document are the foundation of the software design.

When building the application, these concepts are represented as software objects that carry the information and responsibilities related to them.

For example, the Person business concept is represented by a Business Class responsible for managing the information and behavior related to a person.

The same idea is applied to other concepts such as Driver, Application, License, and Test.

This creates a direct connection between the real-world system and the software that represents it.

The Business Layer is responsible for representing these concepts and coordinating the business operations related to them.

The next document explains how the Presentation, Business, and Data Access tiers organize these responsibilities. Later documents examine the patterns used within each tier.


## 8. Summary

The DVLD system is built around a set of connected business concepts that work together to manage the licensing process.

Understanding these concepts and their relationships provides the foundation for understanding how the system is represented in software.

The architecture documents build on this system model by explaining how software responsibilities are divided across the tiers and how each tier applies that separation.
