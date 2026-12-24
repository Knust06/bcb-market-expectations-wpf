# BCB Market Expectations Dashboard

A personal Windows desktop application built with C#/.NET 8 and WPF to query and visualize market expectations published by the Central Bank of Brazil (BCB).

> This is a personal project that uses only public BCB data. It is not an official Polo Capital product and contains no internal company code, data, or intellectual property.

## Why I built it

I keep this project as a personal example of working with public BCB data. One design question is central to the dashboard. When a survey includes forecasts for different months, which observations belong on the same line? The [worked example](docs/guide.md#worked-example-grid-chart-and-export) shows how four rows become two plotted points while the export preserves the full result.

## Features

- Asynchronous queries to the public BCB REST API.
- IPCA, IGP-M, and Selic indicator selection.
- Start and end date filters.
- Detailed results displayed in a WPF `DataGrid`.
- Charts of returned mean values for one reference and calculation base, rendered with OxyPlot.
- Export of the current query results to CSV.

## Technical overview

The application follows MVVM to separate the WPF interface from presentation state and data access:

- `Views` defines the window, filters, grid, chart, and commands.
- `ViewModels` coordinates asynchronous searches, chart updates, and CSV export.
- `Services` queries the public BCB OData service through `HttpClient`.
- `Models` represents indicators and market-expectation records.
- `Helpers` provides command and property-change infrastructure for WPF bindings.

The API integration uses the public BCB Expectations OData service and selects the monthly expectations or Selic resource according to the chosen indicator.

## Technologies

- C# and `.NET 8` with the `net8.0-windows` target framework.
- WPF with MVVM and asynchronous REST API calls.
- OxyPlot.Wpf `2.1.2` for charts.
- Newtonsoft.Json `13.0.3` for OData response deserialization.
- ClosedXML `0.102.2` and System.Drawing.Common `8.0.6`, as declared by the project file.

## Requirements

- Windows.
- .NET 8 SDK.
- Visual Studio 2022 or another development environment compatible with .NET 8 WPF projects.
- Internet access when querying the public BCB API.

## Build and run

```bash
git clone https://github.com/Knust06/bcb-market-expectations-wpf.git
cd bcb-market-expectations-wpf
dotnet restore
dotnet build ExpectativaMensalPolo.sln
dotnet run --project ExpectativaMensalPolo/ExpectativaMensalPolo.csproj
```

Use the indicator and date filters in the application, select **Buscar**, and optionally export the returned rows as a CSV file.

## Data and project scope

All displayed information comes from public market-expectation endpoints maintained by the Central Bank of Brazil. The application contains no private or corporate data. Availability and response formats remain dependent on the external BCB service.

This repository is maintained as a personal portfolio and learning project. It does not represent professional source code produced for Polo Capital or any other employer; professional code is maintained in private Azure Repos.

## Author

[Lucas Knust](https://www.linkedin.com/in/lucas-knust/)

## Documentation

Read the [Field guide](docs/guide.md) for query interpretation, chart filtering, CSV details and troubleshooting, or open the [Offline HTML](docs/guide.html) in a browser from a local checkout.
