# Library Console Application

![C#](https://img.shields.io/badge/C%23-Console-239120?style=for-the-badge&logo=csharp)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet)

A C# console application targeting **.NET Framework 4.7.2**. The program presents a menu for Manager, Accountant, Customer and Exit workflows.

## 📌 Table of Contents
- [Overview](#-overview)
- [Features](#-features)
- [Project Structure](#-project-structure)
- [Technology](#-technology)
- [Build and Run](#-build-and-run)
- [Dependency Limitation](#-dependency-limitation)
- [Security Notes](#-security-notes)

## 🎯 Overview

The application starts in Program.Main and displays a console menu. The Manager and Accountant login paths call Class1.LogIn from the external POST namespace. Customer, manager and accountant workflows are separated into their own classes.

## ✨ Features

| Menu Option | Responsibility |
|---|---|
| Manager | Manager workflow in MANAGER.cs. |
| Accountant | Accountant workflow in ACCOUNTANT.cs. |
| Customer | Customer workflow in CUSTOMER.cs. |
| Exit | Closes the menu loop. |

## 🗂️ Project Structure

| File | Purpose |
|---|---|
| Program.cs | Main menu and workflow selection. |
| MANAGER.cs | Manager operations. |
| ACCOUNTANT.cs | Accountant operations. |
| CUSTOMER.cs | Customer operations. |
| MODEL.cs | Shared model and login values. |
| App.config | Application configuration. |

## 🧰 Technology

| Category | Technology |
|---|---|
| Language | C# |
| Project Type | Console application |
| Target | .NET Framework 4.7.2 |
| IDE / Build | Visual Studio, MSBuild |
| External Dependency | POST.dll |

## 🚀 Build and Run

### Requirements
- Windows
- Visual Studio with .NET Framework 4.7.2 targeting pack
- Compatible build of the external POST.dll

### Steps
1. Clone the repository:
   ~~~bash
   git clone https://github.com/ahmadyoussefabuhassan/LIBRARY.git
   cd LIBRARY
   ~~~
2. Open LIBRARY.sln in Visual Studio.
3. Ensure the external assembly dependency is available at the path expected by the project.
4. Build the solution and run the LIBRARY console project.

## ⚠️ Dependency Limitation

The project file references POST.dll using a relative path outside the repository: ../../POST/POST/bin/Debug/POST.dll. That assembly is not included in this repository. Therefore, a fresh clone is not self-contained and may fail to build until the dependency is provided or replaced.

## 🔐 Security Notes

- The current program and MODEL class contain hard-coded login-related values. Treat them as learning/demo data only.
- Do not reuse hard-coded credentials for real users.
- A future improvement would be to move authentication to a dedicated service and store only securely hashed passwords.

---

**Maintainer:** Ahmad Youssef Abu Hassan
