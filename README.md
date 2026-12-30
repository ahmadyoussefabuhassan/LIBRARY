# Library Console Application

This is a C# console application targeting **.NET Framework 4.7.2**. The program presents a menu for Manager, Accountant, Customer and Exit workflows.

## What the code currently does
- Starts a console menu from Program.Main.
- Manager and Accountant login flows call methods on the external POST namespace (Class1.LogIn).
- Customer, manager and accountant workflows are implemented in separate classes.
- Shared data and login values are held in the MODEL class.

## Technology
- C#, .NET Framework 4.7.2
- Visual Studio / MSBuild
- External POST.dll dependency

## Important build limitation
The project file references POST.dll through a relative path outside this repository: `..\..\POST\POST\bin\Debug\POST.dll`. That dependency is not included in this repository. As a result, a fresh clone may fail to build until the required compatible assembly is supplied at that path or the dependency is replaced. Do not assume the project is independently runnable from this repository alone.

## Build
1. Use Windows and Visual Studio with the .NET Framework 4.7.2 targeting pack.
2. Clone this repository and open LIBRARY.sln.
3. Provide the compatible POST.dll dependency at the referenced path, or update the project reference to a valid local dependency.
4. Build the LIBRARY project and run the console application.

## Security note
Review the hard-coded login flow and MODEL values before using this as anything other than a learning exercise. Never use hard-coded credentials for real users.

---

Maintainer: Ahmad Youssef Abu Hassan.
