# Employee Management System

An object-oriented C# (.NET) console application for managing employee records with SQLite persistence.

## Features & Object-Oriented Design
- **Abstraction & Interfaces (`IPayable`, `Employee`):** Defines a shared pay calculation contract and abstract base behavior for organizational staff.
- **Inheritance & Polymorphism (`HourlyEmployee`, `SalariedEmployee`):** Supports role-specific compensation logic (including overtime calculation for hourly staff and monthly salary breakdown for salaried staff) through polymorphic calls.
- **Composition (`JobDetails`):** Encapsulates department and office location details within employee records.
- **Constructors & Access Specifiers:** Uses overloaded constructor chaining along with `public`, `protected`, and `private` access modifiers to protect internal state.
- **SQLite Database Persistence (`EmployeeRepository`):** Implements full Create, Read, Update, and Delete (CRUD) operations backed by `Microsoft.Data.Sqlite`.

## Video Walkthrough
- **Project & Code Walkthrough (~5 Minutes):** `[(https://youtu.be/taateJA67ZI)]`

## Project Summary
The **Employee Management System** was developed across five iterative phases to bring together user interaction design, object-oriented architecture, encapsulation, and relational database persistence into a single cohesive .NET console application. Starting from initial user workflows and class design diagrams, the application evolved through inheritance, composition, interfaces, abstract methods, constructor overloading, and strict access specifiers before integrating SQLite CRUD operations via `Microsoft.Data.Sqlite`. Building the system incrementally reinforced how clean class boundaries, parameterized data access, and clear documentation work together in a maintainable software project.
