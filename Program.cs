  using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_Management_System

{
    internal class Program
    {
        static void Main(string[] args)
        {
            // =====================================
            //  MAIN PROGRAM
            // =====================================


            Console.WriteLine("====================================");
            Console.WriteLine(" VEHICLE INFORMATION MANAGEMENT");
            Console.WriteLine("====================================");

            // -------- CAR INFORMATION --------

            Console.WriteLine("\nEnter Car Information");

            Console.Write("Model No: ");
            string carModel = Console.ReadLine() ?? "";

            int carYear = ReadInt("Year Make: ");
            int seats = ReadInt("Number of Seat: ");
            int carGears = ReadInt("Number of Gear: ");
            int doors = ReadInt("Number of Door: ");
            decimal carCC = ReadDecimal("Engine Capacity in CC: ");

            Car car = new Car(
                carModel,
                carYear,
                seats,
                carGears,
                doors,
                carCC
            );

            // Multiple interior designs

            int interiorCount = ReadInt(
                "\nHow many interior designs? ");

            for (int i = 0; i < interiorCount; i++)
            {
                Console.Write("Enter Interior Design " + (i + 1) + ": ");
                car.AddInteriorDesign(Console.ReadLine() ?? "");
            }

            // -------- MOTORCYCLE INFORMATION --------

            Console.WriteLine("\nEnter Motorcycle Information");

            Console.Write("Model No: ");
            string bikeModel = Console.ReadLine() ?? "";

            int bikeYear = ReadInt("Year Make: ");
            int bikeGears = ReadInt("Number of Gear: ");

            Console.Write("Starting Method: ");
            string startingMethod = Console.ReadLine() ?? "";

            decimal bikeCC = ReadDecimal("Engine Capacity in CC: ");
            decimal power = ReadDecimal("Maximum Power in BHP: ");
            decimal torque = ReadDecimal("Maximum Torque in NM: ");
            decimal mileage = ReadDecimal("Mileage in KMPL: ");

            Console.Write("Cooling: ");
            string cooling = Console.ReadLine() ?? "";

            Console.Write("Front Brake: ");
            string frontBrake = Console.ReadLine() ?? "";

            Console.Write("Rear Brake: ");
            string rearBrake = Console.ReadLine() ?? "";

            Motorcycle motorcycle = new Motorcycle(
                bikeModel,
                bikeYear,
                bikeGears,
                startingMethod,
                bikeCC,
                power,
                torque,
                mileage,
                cooling,
                frontBrake,
                rearBrake
            );

            // Multiple exterior designs

            int exteriorCount = ReadInt(
                "\nHow many exterior designs? ");

            for (int i = 0; i < exteriorCount; i++)
            {
                Console.Write("Enter Exterior Design " + (i + 1) + ": ");
                motorcycle.AddExteriorDesign(
                    Console.ReadLine() ?? "");
            }

            // -------- POLYMORPHISM --------

            Vehicle[] vehicles = { car, motorcycle };

            Console.WriteLine("\n\n========== VEHICLE DETAILS ==========");

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayInfo();
            }

            Console.WriteLine("\nProgram Completed Successfully!");
            Console.ReadKey();
        }

        // Integer input validation

        static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Please enter a valid integer!");
            }
        }

        // Decimal input validation

        static decimal ReadDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Please enter a valid number!");
            }
        }

        // =====================================
        // 1. ENUM
        // =====================================

        public enum VehicleType
        {
            Car,
            Motorcycle
        }

        // =====================================
        // 2. INTERIOR DESIGN INTERFACE
        // =====================================

        public interface IInteriorDesign
        {
            void AddInteriorDesign(string design);
            void ShowInteriorDesign();
        }

        // =====================================
        // 3. EXTERIOR DESIGN INTERFACE
        // =====================================

        public interface IExteriorDesign
        {
            void AddExteriorDesign(string design);
            void ShowExteriorDesign();
        }

        // =====================================
        // 4. ABSTRACT VEHICLE CLASS
        // =====================================

        public abstract class Vehicle
        {
            public string ModelNo { get; set; }
            public int YearMake { get; set; }
            public decimal EngineCapacity { get; set; }
            public VehicleType VehicleType { get; protected set; }

            protected Vehicle(
                string modelNo,
                int yearMake,
                decimal engineCapacity,
                VehicleType vehicleType)
            {
                ModelNo = modelNo;
                YearMake = yearMake;
                EngineCapacity = engineCapacity;
                VehicleType = vehicleType;
            }

            protected void ShowCommonInfo()
            {
                Console.WriteLine("Model No: " + ModelNo);
                Console.WriteLine("Year Make: " + YearMake);
                Console.WriteLine("Engine Capacity: " +
                                  EngineCapacity + " CC");
                Console.WriteLine("Vehicle Type: " + VehicleType);
            }

            public abstract void DisplayInfo();
        }

        // =====================================
        // 5. TWO WHEELER CLASS
        // =====================================

        public abstract class TwoWheeler : Vehicle, IExteriorDesign
        {
            public int NumberOfGear { get; set; }
            public string StartingMethod { get; set; }

            private List<string> exteriorDesigns = new List<string>();

            protected TwoWheeler(
                string modelNo,
                int yearMake,
                int gear,
                string startingMethod,
                decimal engineCapacity)
                : base(modelNo, yearMake, engineCapacity,
                       VehicleType.Motorcycle)
            {
                NumberOfGear = gear;
                StartingMethod = startingMethod;
            }

            public void AddExteriorDesign(string design)
            {
                exteriorDesigns.Add(design);
            }

            public void ShowExteriorDesign()
            {
                Console.WriteLine("\nExterior Designs:");

                foreach (string design in exteriorDesigns)
                {
                    Console.WriteLine("- " + design);
                }
            }

            public abstract override void DisplayInfo();
        }

        // =====================================
        // 6. FOUR WHEELER CLASS
        // =====================================

        public abstract class FourWheeler : Vehicle, IInteriorDesign
        {
            public int NumberOfSeat { get; set; }
            public int NumberOfGear { get; set; }
            public int NumberOfDoor { get; set; }

            private List<string> interiorDesigns = new List<string>();

            protected FourWheeler(
                string modelNo,
                int yearMake,
                int seat,
                int gear,
                int door,
                decimal engineCapacity)
                : base(modelNo, yearMake, engineCapacity,
                       VehicleType.Car)
            {
                NumberOfSeat = seat;
                NumberOfGear = gear;
                NumberOfDoor = door;
            }

            public void AddInteriorDesign(string design)
            {
                interiorDesigns.Add(design);
            }

            public void ShowInteriorDesign()
            {
                Console.WriteLine("\nInterior Designs:");

                foreach (string design in interiorDesigns)
                {
                    Console.WriteLine("- " + design);
                }
            }

            public abstract override void DisplayInfo();
        }

        // =====================================
        // 7. CAR CLASS
        // =====================================

        public sealed class Car : FourWheeler
        {
            public Car(
                string modelNo,
                int yearMake,
                int seat,
                int gear,
                int door,
                decimal engineCapacity)
                : base(modelNo, yearMake, seat, gear,
                       door, engineCapacity)
            {
            }

            public override void DisplayInfo()
            {
                Console.WriteLine("\n========== CAR INFORMATION ==========");

                ShowCommonInfo();

                Console.WriteLine("Number of Seat: " + NumberOfSeat);
                Console.WriteLine("Number of Gear: " + NumberOfGear);
                Console.WriteLine("Number of Door: " + NumberOfDoor);

                ShowInteriorDesign();
            }
        }

        // =====================================
        // 8. MOTORCYCLE CLASS
        // =====================================

        public sealed class Motorcycle : TwoWheeler
        {
            public decimal MaximumPower { get; set; }
            public decimal MaximumTorque { get; set; }
            public decimal Mileage { get; set; }

            public string Cooling { get; set; }
            public string FrontBrake { get; set; }
            public string RearBrake { get; set; }

            public Motorcycle(
                string modelNo,
                int yearMake,
                int gear,
                string startingMethod,
                decimal engineCapacity,
                decimal maximumPower,
                decimal maximumTorque,
                decimal mileage,
                string cooling,
                string frontBrake,
                string rearBrake)
                : base(modelNo, yearMake, gear,
                       startingMethod, engineCapacity)
            {
                MaximumPower = maximumPower;
                MaximumTorque = maximumTorque;
                Mileage = mileage;
                Cooling = cooling;
                FrontBrake = frontBrake;
                RearBrake = rearBrake;
            }

            public override void DisplayInfo()
            {
                Console.WriteLine(
                    "\n======= MOTORCYCLE INFORMATION =======");

                ShowCommonInfo();

                Console.WriteLine("Number of Gear: " + NumberOfGear);
                Console.WriteLine("Starting Method: " + StartingMethod);
                Console.WriteLine("Maximum Power: " + MaximumPower + " BHP");
                Console.WriteLine("Maximum Torque: " + MaximumTorque + " NM");
                Console.WriteLine("Mileage: " + Mileage + " KMPL");
                Console.WriteLine("Cooling: " + Cooling);
                Console.WriteLine("Front Brake: " + FrontBrake);
                Console.WriteLine("Rear Brake: " + RearBrake);

                ShowExteriorDesign();
            }
        }
    }


}




