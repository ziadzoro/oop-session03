using System;
using System.Globalization;

namespace SmartDelivery
{
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int id, string fullName, string phone)
        {
            DriverId = id;
            FullName = fullName;
            PhoneNumber = phone;
        }
    }

    public class DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }

        public DeliveryAddress(string street, string city)
        {
            Street = street;
            City = city;
        }
    }

    public class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public double Weight { get; set; }
        public double DeliveryFee { get; set; }

        public DeliveryAddress Address { get; }

        public Shipment(string trackingCode, string description, double weight,
                        double deliveryFee, string street = "N/A", string city = "N/A")
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Address = new DeliveryAddress(street, city);
        }

        public virtual double EstimatedCost => DeliveryFee + (Weight * 5);

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, double weight,
                                double deliveryFee, string street = "N/A", string city = "N/A")
            : base(trackingCode, description, weight, deliveryFee, street, city) { }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");
            base.PrintShipment();
        }
    }

    public class ExpressShipment : Shipment
    {
        public double ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, double weight,
                               double deliveryFee, double extraFee,
                               string street = "N/A", string city = "N/A")
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            ExtraFee = extraFee;
        }

        public override double EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; }
        public double CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, double weight,
                                     double deliveryFee, string destinationCountry, double customsFee,
                                     string street = "N/A", string city = "N/A")
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override double EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs report for {TrackingCode} -> {DestinationCountry}");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight,
                                             double deliveryFee, string destinationCountry, double customsFee)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee) { }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Customs report for {TrackingCode} -> {DestinationCountry}");
        }
    }

    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, double weight, double deliveryFee)
            : base(trackingCode, description, weight, deliveryFee) { }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment\n");
            base.PrintShipment();
        }
    }

    public class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[10];
        private int count = 0;

        public Driver Driver { get; set; }

        public void AddShipment(Shipment shipment)
        {
            if (count == shipments.Length)
                Array.Resize(ref shipments, shipments.Length * 2);
            shipments[count++] = shipment;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                        shipments[j] = shipments[j + 1];
                    shipments[--count] = null;
                    return true;
                }
            }
            return false;
        }

        public Shipment this[int index]
        {
            get => (index >= 0 && index < count) ? shipments[index] : null;
            set { if (index >= 0 && index < count) shipments[index] = value; }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                    if (shipments[i].TrackingCode == trackingCode) return shipments[i];
                return null;
            }
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================\n");
            Console.WriteLine($"Driver : {Driver?.FullName}\n");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("------------------------------------------\n");
                shipments[i].PrintShipment();
                Console.WriteLine();
            }
            Console.WriteLine("==========================================");
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    internal class Program
    {
        static string ReadString(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string value = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(value)) return value;
                Console.WriteLine("  Value cannot be empty, try again.");
            }
        }

        static int ReadInt(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                if (int.TryParse(Console.ReadLine(), out int value) && value >= 0) return value;
                Console.WriteLine("  Please enter a valid whole number.");
            }
        }

        static double ReadDouble(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value >= 0)
                    return value;
                Console.WriteLine("  Please enter a valid positive number.");
            }
        }

        static StandardShipment ReadStandard()
        {
            Console.WriteLine("\n--- Standard Shipment ---");
            string code = ReadString("Tracking Code");
            string desc = ReadString("Description");
            double weight = ReadDouble("Weight (KG)");
            double fee = ReadDouble("Delivery Fee (EGP)");
            string street = ReadString("Street");
            string city = ReadString("City");
            return new StandardShipment(code, desc, weight, fee, street, city);
        }

        static ExpressShipment ReadExpress()
        {
            Console.WriteLine("\n--- Express Shipment ---");
            string code = ReadString("Tracking Code");
            string desc = ReadString("Description");
            double weight = ReadDouble("Weight (KG)");
            double fee = ReadDouble("Delivery Fee (EGP)");
            double extra = ReadDouble("Extra Fee (EGP)");
            string street = ReadString("Street");
            string city = ReadString("City");
            return new ExpressShipment(code, desc, weight, fee, extra, street, city);
        }

        static InternationalShipment ReadInternational()
        {
            Console.WriteLine("\n--- International Shipment ---");
            string code = ReadString("Tracking Code");
            string desc = ReadString("Description");
            double weight = ReadDouble("Weight (KG)");
            double fee = ReadDouble("Delivery Fee (EGP)");
            string country = ReadString("Destination Country");
            double customs = ReadDouble("Customs Fee (EGP)");
            string street = ReadString("Street");
            string city = ReadString("City");
            return new InternationalShipment(code, desc, weight, fee, country, customs, street, city);
        }

        static void Main()
        {
            Console.WriteLine("--- Driver ---");
            int driverId = ReadInt("Driver Id");
            string driverName = ReadString("Full Name");
            string driverPhone = ReadString("Phone Number");
            Driver driver = new Driver(driverId, driverName, driverPhone);

            DeliveryCenter center = new DeliveryCenter();
            center.Driver = driver;

            StandardShipment standard = ReadStandard();
            ExpressShipment express = ReadExpress();
            InternationalShipment intl = ReadInternational();

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(intl);

            Console.WriteLine();
            center.PrintAllShipments();

            Console.WriteLine("\nPrinting Using DeliveryHelper...\n");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("\nStandard Shipment Printed Successfully.\n");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("\nExpress Shipment Printed Successfully.\n");
            DeliveryHelper.PrintShipmentDetails(intl);
            Console.WriteLine("\nInternational Shipment Printed Successfully.\n");
            Console.WriteLine("==========================================");

            Console.WriteLine("\nUpdating Weight...\n");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            double newWeight = ReadDouble("Enter new weight (KG)");
            standard.UpdateWeight(newWeight);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            double packing = ReadDouble("Enter extra packing weight (KG)");
            standard.UpdateWeight(newWeight, packing);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine("==========================================");

            Console.WriteLine("\nPrinting Using Shipment[]...\n");
            Shipment[] mixed = { standard, express, intl };
            foreach (Shipment s in mixed)
            {
                s.PrintShipment();
                Console.WriteLine();
            }
            Console.WriteLine("==========================================");

            Console.WriteLine("\nSealed Class & Sealed Method Demo\n");
            CompletedShipment done = new CompletedShipment(
                standard.TrackingCode, standard.Description, standard.Weight, standard.DeliveryFee);
            done.PrintShipment();
            Console.WriteLine();

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                intl.TrackingCode, intl.Description, intl.Weight, intl.DeliveryFee,
                intl.DestinationCountry, intl.CustomsFee);
            priority.GenerateCustomsReport();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}