# Library Loans

[![Build](https://github.com/xDrRam/Examen2/actions/workflows/build.yml/badge.svg)](https://github.com/xDrRam/Examen2/actions/workflows/build.yml)

A Windows desktop app to lend and return library books, built with C#, Windows Forms and MySQL. It started as a university exam.

## Features

- Lend an available book to an active member, with a start date and a due date
- Return a book, which makes it available again
- Report of open loans with the days left, where late loans appear in red

## Design decisions

**A loan is saved in one transaction.** The app marks the book as taken and creates the loan together. If one step fails, neither is saved.

**A book cannot be lent twice.** The update only works if the book is still available (`WHERE id_libro = @l AND disponible = 1`), so two people using the app at the same time cannot lend the same copy.

## Run it

You need Windows, the .NET 10 SDK and Docker. In PowerShell:

```powershell
copy .env.example .env      # then choose your own passwords in .env
docker compose up -d
$env:BIBLIOTECA_DB = "server=localhost;port=3308;user=biblioteca;password=YOUR_MYSQL_PASSWORD;database=db_biblioteca"
dotnet run --project Examen2/Examen2.csproj
```

`init.sql` creates the tables and some sample books the first time the database starts.

## Known limits

- Members and books can only be added directly in the database.
- There is no login.
