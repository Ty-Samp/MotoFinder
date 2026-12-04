using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace MyApplication.DataBase
{
    public class BikeData
    {

        public class Motorcycle
        {
            public int Id { get; set; }
            public string Make { get; set; }
            public string Model { get; set; }
            public int Year { get; set; }
            public int HorsePower { get; set; }
            public double Torque { get; set; }
            public int CC { get; set; }
            public int Cylinders { get; set; }
            public double SeatHeight { get; set; }
            public int TopSpeed { get; set; }
            public double Looks { get; set; }
            public int Reliability { get; set; }
            public int Practicality { get; set; }
            public int Comfort { get; set; }
            public int Electronics { get; set; }
            public double FuelCap { get; set; }
            public int Weight { get; set; }
            public int MSRP { get; set; }
            public double AvgMPG { get; set; }
            public string Fearings { get; set; }
            public string ImageLink { get; set; }
            public bool Favorite { get; set; }
            public double Category { get; set; }
            public bool Compare { get; set; }
            public double Dificulty { get; set; }
        }

        public List<Motorcycle> ReadAllBikes()
        {
            var bikes = new List<Motorcycle>();
            try
            {
                using (var workbook = new XLWorkbook(@"C:\Users\tsamp\OneDrive - Faith Technologies Inc\Documents\DataBases\MotorcycleDatabase.xlsx"))
                {
                    var worksheet = workbook.Worksheet(1);
                    int row = 2;

                    while (!worksheet.Cell(row, 1).IsEmpty())
                    {
                        try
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
                        catch (Exception innerEx)
                        {
                            Console.WriteLine($"Error parsing row {row}: {innerEx.Message}");
                        }

                        row++;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Excel read error: " + ex.Message);
            }

            return bikes;
        }

        public void AddBike(Motorcycle newBike)
        {
            try
            {
                var filePath = @"C:\Users\tsamp\OneDrive - Faith Technologies Inc\Documents\DataBases\MotorcycleDatabase.xlsx";

                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1);

                    // Find the next empty row
                    int row = 2;
                    while (!worksheet.Cell(row, 1).IsEmpty())
                    {
                        row++;
                    }

                    worksheet.Cell(row, 1).Value = newBike.Make;
                    worksheet.Cell(row, 2).Value = newBike.Model;
                    worksheet.Cell(row, 3).Value = newBike.Year;
                    worksheet.Cell(row, 4).Value = newBike.HorsePower;
                    worksheet.Cell(row, 5).Value = newBike.Torque;
                    worksheet.Cell(row, 6).Value = newBike.CC;
                    worksheet.Cell(row, 7).Value = newBike.Cylinders;
                    worksheet.Cell(row, 8).Value = newBike.SeatHeight;
                    worksheet.Cell(row, 9).Value = newBike.TopSpeed;
                    worksheet.Cell(row, 10).Value = newBike.Looks;
                    worksheet.Cell(row, 11).Value = newBike.Reliability;
                    worksheet.Cell(row, 12).Value = newBike.Practicality;
                    worksheet.Cell(row, 13).Value = newBike.Comfort;
                    worksheet.Cell(row, 14).Value = newBike.Electronics;
                    worksheet.Cell(row, 15).Value = newBike.FuelCap;
                    worksheet.Cell(row, 16).Value = newBike.Weight;
                    worksheet.Cell(row, 17).Value = newBike.MSRP;
                    worksheet.Cell(row, 18).Value = newBike.AvgMPG;
                    worksheet.Cell(row, 19).Value = newBike.Fearings;
                    worksheet.Cell(row, 20).Value = newBike.ImageLink;
                    worksheet.Cell(row, 21).Value = newBike.Favorite;

                    // No need to write Id here since it's based on row number

                    workbook.Save();
                }

                Console.WriteLine("Bike added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Excel write error: " + ex.Message);
            }
        }

        public void DeleteBike(Motorcycle bike)
        {
            try
            {
                var filePath = @"C:\Users\tsamp\OneDrive - Faith Technologies Inc\Documents\DataBases\MotorcycleDatabase.xlsx";

                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    int row = 2;

                    while (!worksheet.Cell(row, 1).IsEmpty())
                    {
                        int currentId = row - 1;  // Because Id = row - 1 in ReadAllBikes()

                        if (currentId == bike.Id)
                        {
                            worksheet.Row(row).Delete();
                            Console.WriteLine("Bike deleted successfully.");
                            break;
                        }

                        row++;
                    }

                    workbook.Save();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Excel write error: " + ex.Message);
            }
        }

        public void ToggleFav(Motorcycle bike)
        {
            try
            {
                var filePath = @"C:\Users\tsamp\OneDrive - Faith Technologies Inc\Documents\DataBases\MotorcycleDatabase.xlsx";

                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    int row = 2;
                    bool updated = false;

                    while (!worksheet.Cell(row, 1).IsEmpty())
                    {
                        int currentId = row - 1;

                        if (currentId == bike.Id)
                        {
                            bike.Favorite = !bike.Favorite;
                            worksheet.Cell(row, 21).Value = bike.Favorite;
                            updated = true;
                            break;
                        }

                        row++;
                    }

                    if (updated)
                        workbook.Save();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Excel write error: " + ex.Message);
            }
        }

    }
}
