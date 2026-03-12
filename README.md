# Property Management API

A backend REST API built using ASP.NET Core for managing property records and valuations.

## Features
- Create property records
- Retrieve property list
- Update property details
- Delete property records
- REST API endpoints

## Technologies
- C#
- ASP.NET Core Web API
- Entity Framework
- SQLite

## API Endpoints

GET /api/property  
POST /api/property  
PUT /api/property/{id}  
DELETE /api/property/{id}

## Example JSON

{
  "ownerName": "John Smith",
  "address": "15 Queen St",
  "suburb": "Brisbane City",
  "propertyValue": 850000
}

## How to Run

dotnet restore  
dotnet run

