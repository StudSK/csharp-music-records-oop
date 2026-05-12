# Assignment1 - Classical Music Record Store (C#)

## Overview
This project is a university C# assignment focused on object-oriented modeling and basic data processing.

The application models a classical music record store using the classes `Composer`, `Piece`, `Recording`, and `Purchase`, then loads CSV input files to calculate simple analytics.

## Key Features
- Models domain entities with C# classes and object relationships
- Loads recordings and purchases from CSV files
- Reuses and deduplicates composer and piece objects while loading recordings
- Computes basic analytics:
  - all unique piece titles
  - most popular piece
  - most popular composer
  - best sales day
  - average price for a selected piece (weighted by sold amount)
- Uses `DateTime` for purchase timestamps and day-based analysis

## Project Structure
- `Assignment1.sln`
- `Assignment1/Assignment1.csproj`
- `Assignment1/Composer.cs`
- `Assignment1/Piece.cs`
- `Assignment1/Recording.cs`
- `Assignment1/Purchase.cs`
- `Assignment1/Program.cs`
- `Assignment1/StructureTest.cs`
- `Assignment1/samples/` - sample CSV input files (`recordingsXX.csv`, `purchasesXX.csv`)

## How To Run
1. Open the solution in Visual Studio or VS Code.
2. Build the project:
   - `dotnet build Assignment1.sln`
3. Run the project:
   - `dotnet run --project Assignment1/Assignment1.csproj`

## Sample Input Files
Sample input CSV files are provided in `Assignment1/samples/`.

Each purchases file is designed to match a recordings file with the same index (for example, `purchases03.csv` with `recordings03.csv`).

## Assignment Scope
This repository is intentionally kept simple and focused on coursework requirements:
- OOP data model in C#
- file parsing
- collection usage
- basic analytical logic

It is not intended as a production system.

## Technologies Used
- C#
- .NET 8
- Standard library collections (`List`, `Dictionary`, `HashSet`)
- File I/O (`System.IO`)
- Date and time handling (`DateTime`)

## What I Practiced
- OOP in C#
- file parsing
- collections
- basic data analysis
- DateTime handling

## Note
This project was created as part of university coursework.
