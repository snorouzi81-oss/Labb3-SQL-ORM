# Labb 3 – SQL & ORM

Ett C#-konsolprogram som använder Entity Framework Core (Database First) mot databasen **SchoolDB** från Labb 2.

## Funktioner

- Hämta alla studenter (sortering på för- eller efternamn, stigande eller fallande)
- Hämta alla studenter i en vald klass
- Lägga till ny student
- Hämta personal (alla, eller filtrerat på befattning, t.ex. lärare)
- Lägga till ny personal

## Databas

- SQL Server (SSMS)
- Databasen är skapad i Labb 2 och har utökats med tabellerna `Role` och `GradeType`.
- Modellerna är genererade med `Scaffold-DbContext`.

## Kom igång

- Öppna lösningen i Visual Studio och kör programmet (F5).

## Teknik

- C# / .NET
- Entity Framework Core (SqlServer, Tools, Design)
- Spectre.Console

## Kommentar till läraren

Jag har använt biblioteket **Spectre.Console** för menyer och utskrifter. Anledningen är att det förenklar arbetet och att jag slipper hantera validering av användarens inmatning själv, eftersom menyval (`SelectionPrompt`) och inmatning (`Ask`) redan hanterar ogiltiga val och tomma värden.
