# July17
# StudioGear API

A basic C#/.NET backend practice project focusing on basic API functionality and data handling.

## Overview
Built to practice asynchronous service layers, DTO validation, and separation of concerns.

## What it does
* **CRUD Operations:** Basic endpoints to create, read, and update studio gear entries.
* **DTO Validation:** Separate request objects for creation and updates using data annotations to prevent negative inputs or empty values.
* **Depreciation Logic:** A method that calculates a dynamic 10% annual value loss based on years owned, returned without modifying the raw database state
* **Error Handling:** Implements defensive null checks for missing records during update and retrieval tasks.

## Tech
* C# / .NET
* Entity Framework Core
