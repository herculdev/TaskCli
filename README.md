# Task Tracker CLI

A simple command-line task tracker built with C# and .NET, persisting tasks in a local `tasks.json` file.

## Commands

```bash
dotnet run -- add "Buy groceries"
dotnet run -- update 1 "Buy groceries and cook dinner"
dotnet run -- delete 1
dotnet run -- mark-in-progress 1
dotnet run -- mark-done 1
dotnet run -- list
dotnet run -- list done
dotnet run -- list todo
dotnet run -- list in-progress
dotnet run -- list not-done
