# Notes API

A simple RESTful CRUD API built with **ASP.NET Core Web API (.NET 8)**. This project was developed as part of a backend assessment and demonstrates clean API design, dependency injection, in-memory data storage, and standard CRUD operations.

## Features

* Create a new note
* Retrieve all notes
* Retrieve a note by ID
* Update an existing note
* Delete a note
* In-memory data storage (no database required)
* Swagger/OpenAPI documentation for API testing

## Technologies Used

* ASP.NET Core Web API (.NET 8)
* C#
* Swagger / OpenAPI
* Dependency Injection


## API Endpoints

 Method  Endpoint       Description              
 
 POST    `/notes`       Create a new note        
 GET     `/notes`       Retrieve all notes       
 GET     `/notes/{id}`  Retrieve a specific note 
 PUT     `/notes/{id}`  Update an existing note  
 DELETE  `/notes/{id}`  Delete a note            

## Sample Request

### Create Note

**POST** `/notes`

```json
{
  "title": "Shopping List",
  "content": "Buy milk, bread, and eggs."
}
```

## Getting Started

### Prerequisites

* .NET 8 SDK
* Visual Studio 2022 (or later)

### Installation

1. Navigate to the project directory.

```bash
cd NotesApi
```

2. Restore the dependencies.

```bash
dotnet restore
```

3. Run the application.

```bash
dotnet run
```

## Swagger

After running the application, open the Swagger UI in your browser.

```
https://localhost:<port>/swagger
```

Replace `<port>` with the port assigned to your application.

## Testing the API

Use Swagger to test the endpoints in the following order:

1. Create a note
2. Retrieve all notes
3. Retrieve a note by ID
4. Update the note
5. Delete the note
6. Retrieve all notes again to verify deletion

## Notes

* Data is stored in memory using a `List<Note>`.
* Data will be reset whenever the application is restarted.
* No external database is required.

## Author

**Muhammad Talha Zahid**
**CTO at Code Zyte**
