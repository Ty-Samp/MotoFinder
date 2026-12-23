# How MotoFinder works

The app started with several iterations of a motorcycle library and search page. The current interface combines the fourth search design with the quiz and favorites. Earlier versions and the experimental database project are excluded from this release.

## From quiz to shortlist

The quiz filters by body style, rider height and experience. It also considers comfort, looks, speed, practicality, reliability and price. When too few models match, it progressively relaxes preference thresholds while retaining the category, height and experience filters. The user can then inspect the resulting bikes.

## Project layout

| Location under src/MotoFinder | Responsibility |
| --- | --- |
| Components/Pages | Quiz, search, favorites and error routes |
| Components/Shared | Inspection, comparison and body style dialogs |
| Components/Layout | Navigation and light or dark theme |
| Models/Motorcycle.cs | Specifications and selection state |
| Services/MotorcycleService.cs | Mapping spreadsheet rows, computing difficulty and updating favorites |
| Services/ExcelHandler.cs | Creating the working copy and serializing workbook access within the app process |

Excel keeps local setup simple. Each save rewrites the workbook. A multi-user deployment would need separate user favorites and storage that supports concurrent writes across processes.
