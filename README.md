# MotoFinder

MotoFinder helps riders narrow down a list of motorcycles. Take a quiz about your riding experience, height, preferred body styles and priorities, then compare two bikes side by side and save your favorites.

Built with C#, .NET 10, Blazor Interactive Server, MudBlazor and ClosedXML.

![MotoFinder search results](docs/screenshots/bike-search.png)

## Run locally

Install the .NET 10 SDK. From the folder containing `MotoFinder.sln`, run

```sh
dotnet restore
dotnet run --project src/MotoFinder --launch-profile http
```

Open [localhost:5292](http://localhost:5292). You can also open the solution in an IDE with .NET 10 support.

## Try it out

1. Open **Bike Search** and search for **Alder**. Select a column heading to sort the results.
2. Select the circles next to two bikes, then click **VS** to compare specifications.
3. Star a bike and open **Favorites**. Refresh the page to see the saved selection.
4. Try **Bike Quiz** with several body styles selected and a minimum of one result.

| Bike quiz | Comparison | Favorites |
| --- | --- | --- |
| [View quiz](docs/screenshots/bike-quiz.png) | [View comparison](docs/screenshots/bike-comparison.png) | [View favorites](docs/screenshots/favorites.png) |

## Data and limitations

The demo contains 20 fictional motorcycles. The quiz uses preference filters and simplified scoring rules. The results do not establish whether a real motorcycle will fit a rider.

The app creates a working Excel file on first use. Favorites are shared by everyone using that instance. This setup is intended for a local demo.

[How the project works](docs/development.md) · [Workbook format and reset instructions](docs/data-sources.md)
