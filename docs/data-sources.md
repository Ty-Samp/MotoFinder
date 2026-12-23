# Demo data

The bundled workbook contains fictional examples created for this demo. Each of the five body styles has four examples. The local SVG icons identify categories by color. The body style guide also links to externally hosted photographs that require internet access and may change.

## Workbook layout

Use the first sheet, keep the first row for headings and avoid blank rows. The reader uses column position and stops at the first empty make.

| Columns | Fields in order |
| --- | --- |
| A–D | Make, model, year, horsepower |
| E–I | Torque (lb-ft), displacement (cc), cylinders, seat height (in), top speed (mph) |
| J–N | Looks, reliability, practicality, comfort, electronics |
| O–R | Fuel capacity (US gal), weight (lb), MSRP (USD), average MPG |
| S–V | Fairings, image path or URL, favorite (Boolean), category (integer) |

Category codes are 1 for dual sport, 2 for cruiser, 3 for naked, 4 for sport and 5 for adventure.

## Reset or replace the data

Stop the app. Back up the working file at `src/MotoFinder/App_Data/MotorcycleDatabase.xlsx` before replacing or deleting it. Deleting it resets all favorites when the app next loads the sample. Keep Excel closed while testing edits in the app.

To use another file, point `WorkbookPath` in appsettings.json at a copy with the same column order. Relative paths start in the web project directory. Keep private files outside wwwroot and out of Git.
