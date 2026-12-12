using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1
{
    // --- Domain Model ---
    public class Driver
    {
        public string Id { get; }
        public string Name { get; }
        public double DistanceKm { get; }
        public double Rating { get; }
        public bool IsAvailable { get; set; }

        public Driver(string id, string name, double distanceKm, double rating, bool isAvailable = true)
        {
            Id = id;
            Name = name;
            DistanceKm = distanceKm;
            Rating = rating;
            IsAvailable = isAvailable;
        }

        public override string ToString() => $"{Name} ({DistanceKm} km away, {Rating}★)";
    }

    // --- 1. Strategy Interface ---
    public interface IDriverMatchingStrategy
    {
        Driver? FindBestDriver(IEnumerable<Driver> drivers);
    }

    // --- 2. Concrete Strategies ---
    public class NearestDriverStrategy : IDriverMatchingStrategy
    {
        public Driver? FindBestDriver(IEnumerable<Driver> drivers)
        {
            return drivers
                .Where(d => d.IsAvailable)
                .OrderBy(d => d.DistanceKm)
                .FirstOrDefault();
        }
    }

    public class HighestRatedDriverStrategy : IDriverMatchingStrategy
    {
        private readonly double _maxRadiusKm;

        public HighestRatedDriverStrategy(double maxRadiusKm = 5.0)
        {
            _maxRadiusKm = maxRadiusKm;
        }

        public Driver? FindBestDriver(IEnumerable<Driver> drivers)
        {
            return drivers
                .Where(d => d.IsAvailable && d.DistanceKm <= _maxRadiusKm)
                .OrderByDescending(d => d.Rating)
                .ThenBy(d => d.DistanceKm) // Tie-breaker: closer driver wins
                .FirstOrDefault();
        }
    }

    // --- 3. Context Class ---
    public class RideMatcher
    {
        private IDriverMatchingStrategy _matchingStrategy;

        public RideMatcher(IDriverMatchingStrategy matchingStrategy)
        {
            _matchingStrategy = matchingStrategy ?? throw new ArgumentNullException(nameof(matchingStrategy));
        }

        // Swap strategy dynamically at runtime
        public void SetStrategy(IDriverMatchingStrategy newStrategy)
        {
            _matchingStrategy = newStrategy ?? throw new ArgumentNullException(nameof(newStrategy));
        }

        public Driver? MatchDriver(IEnumerable<Driver> availableDrivers)
        {
            return _matchingStrategy.FindBestDriver(availableDrivers);
        }
    }

    // --- Runner ---
    public class Strategy_pattern
    {
        static void Main(string[] args)
        {
            var drivers = new List<Driver>
            {
                new Driver("D1", "Aman", 1.2, 4.5),
                new Driver("D2", "Rohit", 3.4, 4.95),
                new Driver("D3", "Vikram", 0.8, 4.2, isAvailable: false), // Busy
                new Driver("D4", "Neha", 2.1, 4.85)
            };

            // Start with Nearest Driver Strategy (default for UberGo)
            var matcher = new RideMatcher(new NearestDriverStrategy());
            var matched = matcher.MatchDriver(drivers);
            Console.WriteLine($"[Nearest Strategy] Matched: {matched?.ToString() ?? "No driver found"}");

            // Swap at runtime to Highest Rated Strategy (for UberPremier)
            matcher.SetStrategy(new HighestRatedDriverStrategy(maxRadiusKm: 4.0));
            matched = matcher.MatchDriver(drivers);
            Console.WriteLine($"[Highest-Rated Strategy] Matched: {matched?.ToString() ?? "No driver found"}");
        }
    }
}