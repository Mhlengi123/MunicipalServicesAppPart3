# Municipal Services Application — Parts 1–3

A Windows desktop application built with **C# Windows Forms and .NET Framework 4.8**. The project combines citizen issue reporting, local events and announcements, and service-request tracking using custom data structures.

## Features

### Part 1 — Report Issues
- Capture an issue location, category and description.
- Optionally attach a supporting file.
- Generate a service-request tracking ID.
- Display a submission confirmation and progress feedback.

### Part 2 — Local Events and Announcements
- Browse and search local events.
- Filter events by category or date.
- Add events and view recently accessed items.
- Demonstrate queue, stack, dictionary, sorted dictionary and set operations.
- Provide a recommendation list based on search activity.

### Part 3 — Service Request Status
- Track a service request using its reference ID.
- Filter requests by status.
- Advance request status and retain status history.
- Prioritise urgent requests.
- Display request details and department relationships.
- Demonstrate custom trees, search trees, AVL trees, red-black trees, heaps and graph traversal.

## Technology

- C#
- .NET Framework 4.8
- Windows Forms
- .NET collections as supporting structures
- Custom implementations in the `DataStructures` directory

## Requirements

- Windows 10 or later
- Visual Studio 2019 or 2022
- .NET desktop development workload
- .NET Framework 4.8 targeting pack

## Run

1. Clone the repository.
2. Open `MunicipalServicesApp.sln` in Visual Studio.
3. Confirm the project targets .NET Framework 4.8.
4. Build the solution.
5. Press **F5** to launch the main menu.

Command-line build:

```powershell
msbuild MunicipalServicesApp.csproj /restore /p:Configuration=Release
```

## Project structure

```
MunicipalServicesApp/
├── DataStructures/             # Tree, heap, graph and date-key implementations
├── MainMenuForm.cs              # Main navigation
├── ReportIssuesForm.cs          # Issue reporting
├── EventsForm.cs                # Events and announcements
├── RequestManager.cs            # Service-request state and indexing
├── ServiceRequestStatusForm.cs  # Request tracking UI
├── ServiceRequest.cs            # Request model and status history
└── MunicipalServicesApp.csproj
```

## Notes

- The project is a Windows desktop application, not a web application.
- Sample requests are included to demonstrate the tracking features.
- Data persistence beyond the running application is not claimed by this project documentation.
- Custom data structures are included as part of the coursework demonstration.

## Future improvements

- Add automated tests for each data structure and request-status transition.
- Persist requests and events to a database.
- Add import/export functionality and accessibility checks.
- Include screenshots demonstrating each feature.
