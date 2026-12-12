using System;

namespace ConsoleApp1
{
    // 1. Common Product Interface
    public interface IRide
    {
        string Category { get; }
        int MaxSeats { get; }
        decimal CalculateFare(double distanceKm);
    }

    // 2. Concrete Products
    public class UberGo : IRide
    {
        public string Category => "UberGo";
        public int MaxSeats => 4;
        public decimal CalculateFare(double distanceKm) => 50m + (decimal)distanceKm * 12m;
    }

    public class UberPremier : IRide
    {
        public string Category => "UberPremier";
        public int MaxSeats => 4;
        public decimal CalculateFare(double distanceKm) => 80m + (decimal)distanceKm * 18m;
    }

    public class UberXL : IRide
    {
        public string Category => "UberXL";
        public int MaxSeats => 6;
        public decimal CalculateFare(double distanceKm) => 110m + (decimal)distanceKm * 24m;
    }

    // 3. Simple Factory (Single source of truth for object creation)
    public static class RideFactory
    {
        public static IRide CreateRide(string rideType)
        {
            return rideType?.Trim().ToLower() switch
            {
                "ubergo" => new UberGo(),
                "uberpremier" => new UberPremier(),
                "uberxl" => new UberXL(),
                _ => throw new ArgumentException($"Unsupported ride type: {rideType}")
            };
        }
    }

    // 4. Clean Business Service (Zero knowledge of UberGo, UberPremier, or UberXL!)
    public class RideBookingService
    {
        public void ProcessBooking(string rideType, double distanceKm)
        {
            IRide ride = RideFactory.CreateRide(rideType);
            decimal fare = ride.CalculateFare(distanceKm);

            Console.WriteLine($"Booked {ride.Category} (Seats: {ride.MaxSeats}) | Estimated Fare: ₹{fare}");
        }
    }

    internal class FactoryPattern_Design_Pattern
    {
        static void Main(string[] args)
        {
            var bookingService = new RideBookingService();
            bookingService.ProcessBooking("UberGo", 10);
            bookingService.ProcessBooking("UberXL", 10);
        }
    }
}