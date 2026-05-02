# Student Management System

A complete console-based student management system demonstrating **Object-Oriented Programming (OOP)**, **inheritance**, **polymorphism**, **encapsulation**, and **modern C# features** (collection expressions, null-conditional operators, pattern matching, etc.).

## Features

- **Full CRUD Operations** (Create, Read, Update, Delete)
- **Student Hierarchy** (Student → Freshman, Sophomore, Junior, Senior)
- **Input Validation** (Retry loops for invalid data)
- **Null Safety** (?. and ?? operators)
- **Type Safety** (strong typing, nullable reference types)
- **Exception Handling** (custom error messages)
- **Search by ID** (instant lookup via Dictionary)
- **Search by Last Name** (case-insensitive)
- **Group by Year Level** (filter students by classification)
- **Check Existence** (prevent duplicate IDs)
- **Total Student Count**
- **Interactive Menu** (user-friendly console interface)

## Architecture
```
StudentSystem/
├── Program.cs
├── Models/
│   ├── Student.cs
│   ├── Freshman.cs
│   ├── Sophomore.cs
│   ├── Junior.cs
│   ├── Senior.cs
│   └── YearLevel.cs 
├── Repository/
│   └── StudentRepository.cs 
├── Service/
│   └── StudentService.cs
```

## Tech Stack

| Technology | Version | Purpose |
|------------|---------|---------|
| C# | 10 / 12 | Core Language |
| .NET | 8.0 / 10.0 | Runtime |
| Visual Studio | 2026 | IDE |
| Git | Latest | Version Control |

# C# Features Used

- **Collection expressions** (`[.. students.Values]`)
- **Spread operator** (`..`)
- **Null-conditional operator** (`?.`)
- **Null-coalescing operator** (`??`)
- **Target-typed new** (`new()`)
- **Expression-bodied members** (`=>`)
- **Raw string literals** (`$"""` for multi-line menus)
- **List patterns** (`[]` for empty list initialization)
- **StringComparison** for case-insensitive search
- **DateOnly** for graduation dates
- **TryParse pattern** for safe input validation
- **Guard clauses** for early returns
- **Dictionary<TKey, TValue>** for O(1) lookups

## Validation & Error Handling

- **Input validation loops** (retry until valid)
- **Null reference handling** (`?.`, `??`, `string.IsNullOrWhiteSpace`)
- **Empty collection checks** (before displaying)
- **User-friendly error messages** (not stack traces)
- **Guard clauses** (check existence before operations)

## Project Purpose

This project was developed as a **learning exercise** to demonstrate mastery of:

- **Object-Oriented Programming (OOP)** in C# (inheritance, polymorphism, encapsulation)
- **CRUD operations** with in-memory storage (Dictionary-based repository)
- **Input validation** (retry loops, TryParse, null handling)
- **Modern C# features** (collection expressions, null-conditional operators, raw string literals)
- **Separation of concerns** (Models, Repository, Service layers)

## Learning Objectives

By completing this project, I demonstrated the ability to:

1. **Design and implement** an inheritance hierarchy (Student → Freshman, Sophomore, Junior, Senior)
2. **Implement validation logic** for user inputs (age range, exam scores, date formats)
3. **Use modern C# syntax** (collection expressions, spread operator, raw strings)
4. **Handle edge cases** gracefully (null inputs, invalid data, not-found errors)
5. **Structure code** using layered architecture (Models, Repository, Service)
6. **Build an interactive console menu** with 11 operations
7. Show that programming skills are not defined by one language, whether I use Java or C#.

## Skills Demonstrated

| Skill Category | Specific Skills |
|----------------|-----------------|
| **OOP** | Inheritance, polymorphism, encapsulation |
| **C# Features** | Records, enums, collection expressions, null operators |
| **Data Structures** | Dictionary<TKey, TValue> for O(1) lookups |
| **Error Handling** | TryParse loops, guard clauses, user-friendly messages |
| **Architecture** | Repository Pattern, Service Layer |
| **Input Validation** | Null checks, range validation, format validation |

## What This Project Is NOT

- **Not** a production system (no database persistence)
- **Not** a UI application (console-based for learning)
- **Not** a complete ERP system (focus on core concepts)

## What This Project IS

- A **learning tool** for understanding C# OOP
- A **portfolio piece** demonstrating modern C# practices
- A **foundation** for future expansion (database, web API, GUI) 

## Author

Cole Kenneth B. Silva

BSIT Student, 3rd year
