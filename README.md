Server-Sent Events (SSE) with .NET 10 and Blazor

This project is a complete example of implementing Server-Sent Events in .NET 10 with a Blazor Server frontend.

Project Structure

SSE.Api: Web API project that exposes the SSE endpoints

SSE.Blazor: Blazor Server project that provides the user interface

Features

✅ Server-Sent Events implementation in .NET 10

✅ Blazor Server UI with RTL support

✅ Real-time event display

✅ Ability to start and stop event streaming

✅ Connection and disconnection handling

How to Run
Prerequisites

.NET 10 SDK

Visual Studio 2022 or VS Code

Running the Projects

Start the API project:

cd SSE.Api
dotnet run


The API will run at https://localhost:7000.

In another terminal, start the Blazor project:

cd SSE.Blazor
dotnet run


Blazor will run at https://localhost:7001.

Open your browser and navigate to https://localhost:7001.

API Endpoints
GET /api/events/stream

Main event stream — sends an event every 2 seconds.

GET /api/events/stream/custom?interval=1000

Custom event stream with configurable interval (in milliseconds).

Usage

Open the Events page

Click Start Receiving Events

Events will appear in real time

You can stop the stream using the Stop Receiving button

Important Notes

In Events.razor, make sure the API URL matches the port your API project is running on

Configure CORS properly for production environments

You can test the API via Swagger UI at: https://localhost:7000/swagger