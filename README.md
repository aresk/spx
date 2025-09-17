# Spx API - Student/School Management System (Prototype)

## Overview

This is a backend API for managing students, schools, classes, and related data.  
Built rapidly using **Rapid Application Development (RAD)** principles, it serves as a functional prototype with a scalable structure for future enhancements.
**NOTE:** Parts of the functionality have been removed to make this public. The goal of the RAD approach was to quickly implement basic authentication and a few core CRUD operations — such as adding a user (student) 
to a school — to demonstrate overall structure and flow.

## Key Technologies

- **.NET Core Web API** — Cross-platform, flexible deployment (Linux, Docker, AWS ready)
- **PostgreSQL** — Low-cost, open-source database with future cloud migration in mind
- **Entity Framework Core** — ORM for database access and migrations
- **AutoMapper** — Simplifies mapping between domain models and DTOs
- **JWT Authentication** — Secure login with token-based authentication
- **Swagger** — API documentation for easier frontend integration
- **Repository Pattern & Dependency Injection** — Clean code structure and testability

## Architecture

- Separation of concerns using **Controller**, **Service**, and **Repository** layers
- Basic **role-based authorization middleware**
- Async programming used for database operations (some improvements needed)
- Caching considered and tested but not fully implemented yet

## What Can Be Improved (Immediate Focus)

- Split solution into **separate projects** for API, Domain, Infrastructure, and Application layers
- Add **structured logging** using built-in logging interfaces
- Fix redundant or unnecessary use of `async/await`
- Start adding **unit tests**, especially for service/business logic
- Refine **authorization and role handling**


## Future Considerations

- Introduce caching with Redis or other solutions
- Improve validation on DTOs and input models
- Enhance security with more details


