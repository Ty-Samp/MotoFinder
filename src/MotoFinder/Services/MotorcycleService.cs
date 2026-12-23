using MotoFinder.Models;

namespace MotoFinder.Services;

public sealed class MotorcycleService(ExcelHandler excel)
{
    public List<Motorcycle> ReadAllBikes() => excel.Read(worksheet =>
    {
        var bikes = new List<Motorcycle>();
        for (int row = 2; !worksheet.Cell(row, 1).IsEmpty(); row++)
        {
            bikes.Add(new Motorcycle
            {
                Make = worksheet.Cell(row, 1).GetString(),
                Model = worksheet.Cell(row, 2).GetString(),
                Year = worksheet.Cell(row, 3).GetValue<int>(),
                HorsePower = worksheet.Cell(row, 4).GetValue<int>(),
                Torque = worksheet.Cell(row, 5).GetValue<double>(),
                CC = worksheet.Cell(row, 6).GetValue<int>(),
                Cylinders = worksheet.Cell(row, 7).GetValue<int>(),
                SeatHeight = worksheet.Cell(row, 8).GetValue<double>(),
                TopSpeed = worksheet.Cell(row, 9).GetValue<int>(),
                Looks = worksheet.Cell(row, 10).GetValue<double>(),
                Reliability = worksheet.Cell(row, 11).GetValue<int>(),
                Practicality = worksheet.Cell(row, 12).GetValue<int>(),
                Comfort = worksheet.Cell(row, 13).GetValue<int>(),
                Electronics = worksheet.Cell(row, 14).GetValue<int>(),
                FuelCap = worksheet.Cell(row, 15).GetValue<double>(),
                Weight = worksheet.Cell(row, 16).GetValue<int>(),
                MSRP = worksheet.Cell(row, 17).GetValue<int>(),
                AvgMPG = worksheet.Cell(row, 18).GetValue<double>(),
                Fearings = worksheet.Cell(row, 19).GetString(),
                ImageLink = worksheet.Cell(row, 20).GetString(),
                Favorite = worksheet.Cell(row, 21).GetValue<bool>(),
                Category = worksheet.Cell(row, 22).GetValue<int>(),
                Id = row - 1,
                Compare = false,
                Dificulty = Math.Round(worksheet.Cell(row, 16).GetValue<int>()*0.04 + Math.Pow(worksheet.Cell(row, 8).GetValue<double>()-20, 1.3),1)
            });
        }
        return bikes;
    });

    public void ToggleFav(Motorcycle bike)
    {
        bool favorite = !bike.Favorite;
        excel.Update(sheet => sheet.Cell(bike.Id + 1, 21).Value = favorite);
        bike.Favorite = favorite;
    }
}
