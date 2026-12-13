using System;
/*
 * The core difference comes down to scale and grouping:
Factory Pattern (Factory Method) creates one single product (e.g., an IVehicle).
Abstract Factory Pattern creates an entire family of related products that belong together (e.g., an IVehicle + IPaymentGateway +
IReceiptGenerator for a specific region).
 */
namespace ConsoleApp1
{
    // ==========================================
    // 1. Abstract Product Interfaces (The Family)
    // ==========================================
    public interface IVehicle
    {
        string ModelName { get; }
        decimal CalculateBaseFare(double distanceKm);
    }

    public interface IPaymentGateway
    {
        void ProcessPayment(decimal amount);
    }

    public interface IReceiptGenerator
    {
        void GenerateReceipt(string rideId, decimal amount);
    }

    // ==========================================
    // 2. Concrete Products — INDIA Family
    // ==========================================
    public class AutoRickshaw : IVehicle
    {
        public string ModelName => "Uber Auto (Bajaj RE)";
        public decimal CalculateBaseFare(double distanceKm) => 30m + (decimal)distanceKm * 10m;
    }

    public class UpiPaymentGateway : IPaymentGateway
    {
        public void ProcessPayment(decimal amount)
            => Console.WriteLine($"[UPI] Deducted ₹{amount} via UPI ID.");
    }

    public class GstReceiptGenerator : IReceiptGenerator
    {
        public void GenerateReceipt(string rideId, decimal amount)
            => Console.WriteLine($"[GST Invoice] Ride #{rideId} | Total: ₹{amount} (incl. 5% GST)");
    }

    // ==========================================
    // 3. Concrete Products — US Family
    // ==========================================
    public class YellowSedan : IVehicle
    {
        public string ModelName => "UberX Sedan (Toyota Camry)";
        public decimal CalculateBaseFare(double distanceKm) => 5m + (decimal)distanceKm * 1.5m;
    }

    public class StripePaymentGateway : IPaymentGateway
    {
        public void ProcessPayment(decimal amount)
            => Console.WriteLine($"[Stripe] Charged ${amount} to Credit Card.");
    }

    public class UsTaxReceiptGenerator : IReceiptGenerator
    {
        public void GenerateReceipt(string rideId, decimal amount)
            => Console.WriteLine($"[US Receipt] Trip #{rideId} | Total: ${amount} (State Tax included)");
    }

    // ==========================================
    // 4. Abstract Factory Interface
    // ==========================================
    public interface IRegionalRideFactory
    {
        IVehicle CreateVehicle();
        IPaymentGateway CreatePaymentGateway();
        IReceiptGenerator CreateReceiptGenerator();
    }

    // ==========================================
    // 5. Concrete Factories (One per Ecosystem)
    // ==========================================
    public class IndiaRideFactory : IRegionalRideFactory
    {
        public IVehicle CreateVehicle() => new AutoRickshaw();
        public IPaymentGateway CreatePaymentGateway() => new UpiPaymentGateway();
        public IReceiptGenerator CreateReceiptGenerator() => new GstReceiptGenerator();
    }

    public class UsRideFactory : IRegionalRideFactory
    {
        public IVehicle CreateVehicle() => new YellowSedan();
        public IPaymentGateway CreatePaymentGateway() => new StripePaymentGateway();
        public IReceiptGenerator CreateReceiptGenerator() => new UsTaxReceiptGenerator();
    }

    // ==========================================
    // 6. Client Code (100% Decoupled from Concrete Classes!)
    // ==========================================
    public class GlobalRideBookingService
    {
        private readonly IVehicle _vehicle;
        private readonly IPaymentGateway _paymentGateway;
        private readonly IReceiptGenerator _receiptGenerator;

        // Client only talks to the Abstract Factory and Abstract Products
        public GlobalRideBookingService(IRegionalRideFactory factory)
        {
            _vehicle = factory.CreateVehicle();
            _paymentGateway = factory.CreatePaymentGateway();
            _receiptGenerator = factory.CreateReceiptGenerator();
        }

        public void CompleteRide(string rideId, double distanceKm)
        {
            Console.WriteLine($"Vehicle Assigned: {_vehicle.ModelName}");
            decimal fare = _vehicle.CalculateBaseFare(distanceKm);
            _paymentGateway.ProcessPayment(fare);
            _receiptGenerator.GenerateReceipt(rideId, fare);
        }
    }

    // ==========================================
    // 7. Runner
    // ==========================================
    public class Abstract_Factory_Pattern
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Booking in Gurugram (India Region) ---");
            IRegionalRideFactory indiaFactory = new IndiaRideFactory();
            var indiaBooking = new GlobalRideBookingService(indiaFactory);
            indiaBooking.CompleteRide("IND-101", 8.0);

            Console.WriteLine("\n--- Booking in San Francisco (US Region) ---");
            IRegionalRideFactory usFactory = new UsRideFactory();
            var usBooking = new GlobalRideBookingService(usFactory);
            usBooking.CompleteRide("US-202", 8.0);
        }
    }
}