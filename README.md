# MotoFinder

MotoFinder helps riders narrow down **86 motorcycles from 12 manufacturers**. Take a quiz to build a shortlist, compare two bikes side by side, and save your favorites.

Built with **C#**, **.NET 9**, **Blazor Interactive Server**, **MudBlazor**, and **ClosedXML**.

![MotoFinder quiz with body style and riding preference options](docs/screenshots/bike-quiz.png)

## Try it out

1. Open **Bike Search** and type `Ninja`. Click the MSRP column heading to sort the results by price.
2. Select the circles beside the **Ninja 500** and **Ninja 650**, then click **VS** to compare their horsepower, torque, weight, and seat height.
3. Star a bike, open **Favorites**, and refresh the page to see your saved selection.
4. Open **Bike Quiz** and select **Sport** and **Naked**. Enter your height and riding experience, then rate priorities such as comfort, speed, and price to see which bikes match.

## Run locally

Install the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0). From the folder containing `MotoFinder.sln`, run the following commands.

```sh
dotnet restore
dotnet run --project src/MotoFinder --launch-profile http
```

Open [http://localhost:5292](http://localhost:5292). You can also open `MotoFinder.sln` in Visual Studio with .NET 9 support and press **F5**.

## Motorcycle data

MotoFinder reads motorcycle specifications, ratings, and image links from an Excel workbook using ClosedXML. The current catalog covers four body styles.

| Body style | Motorcycles |
| --- | ---: |
| Naked | 32 |
| Sport | 29 |
| Cruiser | 18 |
| Dual sport | 7 |
| **Total** | **86** |

The quiz also offers **Adventure**, but the current workbook has no adventure bikes. Selecting only that category returns no matches.

## How it works

- **Quiz** filters bikes by body style, height, and experience. If too few models match, it gradually relaxes preference thresholds while keeping those three filters in place.
- **Search and comparison** let you filter by make or model, sort specifications, and compare two bikes without leaving the results page.
- **Favorites** are saved in the working Excel file. Everyone using the same file shares the same favorites.

## Limitations

The quiz uses simplified scoring rules. A match is a starting point for research and cannot confirm how a motorcycle will fit you. Motorcycle photos load from external websites and may become unavailable if the links change.

## Screenshots and documentation

The following screenshots show the interface with an earlier sample dataset.

[Bike Search](docs/screenshots/bike-search.png) · [Comparison](docs/screenshots/bike-comparison.png) · [Favorites](docs/screenshots/favorites.png)

[Project structure](docs/development.md) · [Workbook format and reset instructions](docs/data-sources.md)
