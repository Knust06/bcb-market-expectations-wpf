# BCB Market Expectations field guide

This Windows application queries public Central Bank of Brazil (BCB) market expectations and displays the returned rows alongside a chart. It is maintained as a personal project using public data.

## Run on Windows

Install the .NET 8 SDK and use a Windows environment with WPF support. Internet access is required for queries. From the repository root:

```powershell
dotnet restore
dotnet build ExpectativaMensalPolo.sln
dotnet run --project ExpectativaMensalPolo/ExpectativaMensalPolo.csproj
```

The project targets `net8.0-windows`; see the [project file](../ExpectativaMensalPolo/ExpectativaMensalPolo.csproj) for dependencies.

## Query and interpret results

1. Select **IPCA**, **IGP-M** or **Selic**. The placeholder is not an indicator.
2. Choose start and end dates and select **Buscar**. The default interval is one month before today through today. Future dates are rejected by the interface, and a start date after the end date shows a message instead of running the query.
3. Inspect the grid. The service sends an inclusive date filter to BCB. Selic uses `ExpectativasMercadoSelic`; the other choices use `ExpectativaMercadoMensais` ([service](../ExpectativaMensalPolo/Services/ApiService.cs)).

The grid shows returned records, including their reference dates and calculation bases. The chart is a narrower view: it keeps only base 0, chooses the reference with the most rows in the returned data, then plots each selected row's mean by date. For Selic, the meeting is used as the reference when present; otherwise the reference date is used. It does not calculate a daily average over all references. Ties depend on the order returned. If there are no base 0 rows, the series is empty. See [chart logic](../ExpectativaMensalPolo/ViewModels/MainViewModel.cs).

## Worked example: grid, chart and export

Suppose an IPCA query returns these illustrative rows (not actual BCB observations):

| Date | Reference | Base | Mean |
|---|---|---:|---:|
| 2026-01-02 | 2026-02 | 0 | 0.42 |
| 2026-01-03 | 2026-02 | 0 | 0.43 |
| 2026-01-03 | 2026-03 | 0 | 0.50 |
| 2026-01-03 | 2026-02 | 1 | 0.44 |

The grid retains all four. The chart keeps the first three base 0 rows, chooses `2026-02` because it occurs twice, and plots 0.42 and 0.43 on their respective dates. The CSV contains all four rows and the other exported fields, including base 1. It does not export just the two chart points.

## Data flow

The [window](../ExpectativaMensalPolo/Views/MainWindow.xaml) binds its filters, grid and plot to `MainViewModel`. `BuscarExpectativasCommand` calls `BuscarExpectativas`, which passes the selected indicator and dates to `ApiService.ObterExpectativasAsync`. The service builds an OData request and deserializes its `value` into `Expectativa` records. The view model replaces `Expectativas` and calls `AtualizarGrafico`; `ExportarCsvCommand` reads that same collection independently. See the [model](../ExpectativaMensalPolo/Models/Expectativa.cs) and [view model](../ExpectativaMensalPolo/ViewModels/MainViewModel.cs).

## Export and inspect CSV

After a successful query with rows, select **Exportar CSV** and choose a destination. Export contains all current grid records, not only the plotted subset. The comma-separated file uses invariant numeric formatting and `yyyy-MM-dd` dates; configure the spreadsheet import accordingly. Its columns include the reference date, the Selic meeting and the calculation base. The exporter does not implement general CSV quoting, so inspect the output if source text contains commas or line breaks. With no rows, export does nothing.

## Troubleshooting and verification

- Select an indicator if prompted. Choose a smaller interval if results are unexpected.
- API and network errors appear in a dialog. Verify connectivity and BCB service availability before retrying; external response shape and availability can change.
- Compare a grid row with the CSV and confirm that the chart title identifies the selected reference. An empty chart can coexist with grid rows because the chart filters on base 0.
- The service does not explicitly follow OData continuation links; a response limited by the server may not represent every available record.
