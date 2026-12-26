# Folio Library

A .NET 10 library management application with a browser interface served by the API.

## Run locally

1. Install the .NET 10 SDK and have a SQL Server instance available.
2. Configure `ConnectionStrings:DefaultConnection` for your SQL Server instance in the application configuration or environment.
3. Configure the existing JWT settings for your environment.
4. From the LibraryApi directory, run `dotnet ef database update` to apply the migrations.
5. Run `dotnet run --launch-profile http` and open http://localhost:5108.

The interface supports catalog search, book creation, editing and deletion, borrowing, and loan returns. Sign in using an existing account or register as a member. Book management and the loan desk require an administrator account. The API enforces the existing role requirements.

## API

| Method | Route | Purpose |
| --- | --- | --- |
| GET | /api/book?search=term | List or search books |
| GET | /api/book/{id} | Get a book |
| POST | /api/book | Create a book |
| PUT | /api/book/{id} | Update a book |
| DELETE | /api/book/{id} | Delete a book without loan history |
| POST | /api/book/borrow/{id} | Borrow a copy with borrower and days |
| GET | /api/loans?activeOnly=true | List active loans |
| POST | /api/loans/{id}/return | Return a loan |

Borrow requests use a JSON body such as `{"borrower":"Alex Morgan","days":14}`. Existing copy counts are retained when the loan migration is applied. Loans created before this feature do not have individual loan records.
