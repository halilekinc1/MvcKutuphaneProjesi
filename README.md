# MvcKutuphaneProjesi (Library Management)

## Project Overview

A library management web application built with ASP.NET MVC 5 and Entity Framework 6 on SQL Server. It manages books, authors, categories, members, staff, loans, announcements and messages, and has separate member and admin sign-in pages. The user interface is in Turkish.

## Features

Based on the controllers and views in the source:

- Books, authors and categories: list, add, update and delete
- Members and staff: list, add, update and delete; member registration page
- Loans: lend a book, return a book, update a loan (`TBLHAREKETLER`); a fines table (`TBLCEZALAR`) exists in the data model
- Announcements: list, details, add, update and delete
- Internal messages: inbox, sent and new message
- Member panel (`Panelim`, requires sign-in) and member reading history
- Statistics pages (`istatistik`), gallery and image upload
- Member sign-in and admin sign-in (forms authentication)
- Paged lists (PagedList.Mvc) and DataTables-based tables

## Technologies Used

- C#, ASP.NET MVC 5 (Razor), .NET Framework 4.8
- Entity Framework 6.2.0 (database-first model `Models/Entity/Model1.edmx`)
- SQL Server
- PagedList / PagedList.Mvc, DataTables and Bootstrap front-end assets
- Several bundled front-end templates (`web`, `web2`, `web3`, `webhava`, `weblogin`, `webpanel`, `webregister`)

## Project Structure

```
MvcKutuphane.sln
MvcKutuphane/
├── Controllers/      Book, Author, Category, Member, Staff, Loan, Announcement, Message, Login, ...
├── Models/Entity/    EF model (Model1.edmx) and entity classes (TBLKITAP, TBLUYELER, ...)
├── Models/Siniflarim Helper classes
├── Views/            Razor views per controller
├── App_Start/        Routing, bundles, filters
├── Content/, Scripts/ Front-end libraries
├── web*/             Bundled front-end templates
└── Web.config
```

## Installation

Requirements: Windows, Visual Studio with the ASP.NET and web development workload, IIS Express, SQL Server.

1. Clone the repository.
2. Create the `DB_LIBRARY` database. No schema script or database backup is provided (a backup that was previously committed was removed because it may contain personal data); `Models/Entity/Model1.edmx` shows the expected tables.
3. Open `MvcKutuphane.sln`, restore NuGet packages and run with IIS Express.

## Configuration

Connection strings are in `MvcKutuphane/Web.config` and use local SQL Server with Windows integrated security (no credentials are stored in the repository). Check that the `initial catalog` (`DB_LIBRARY`) matches your database.

> Database backups (`*.bak`) are git-ignored. Do not publish real member data.

## Usage

Run the project from Visual Studio (F5). The default route is `Home/Index`. Members sign in through the `Login` pages (`GirisYap`); administrators use `AdminGiris`.

## Screenshots

No screenshots are included yet.

## Testing

The project has no automated tests. `Views/Home/Test2.cshtml` and `Deneme.cshtml` are experimental pages, not tests.

## Future Improvements

- Protect the admin management controllers with `[Authorize]` (currently only `PanelimController` uses it).
- Store hashed passwords instead of plain-text values.
- Validate uploaded file type and size in the image upload action.
- Remove experimental pages and unused front-end templates.
- Provide a schema script and anonymised sample data.
- Add automated tests.

## License

No license has been specified for this repository. Bundled front-end libraries and templates keep their own licenses.
