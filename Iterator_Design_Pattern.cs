using System;
using System.Collections.Generic;

namespace ConsoleApp1.IteratorPattern
{
    // 1. Domain Model
    public class Trip
    {
        public string TripId { get; }
        public string Route { get; }

        public Trip(string tripId, string route)
        {
            TripId = tripId;
            Route = route;
        }
    }

    // 2. Iterator Interface
    public interface IIterator<T>
    {
        bool HasNext();
        T Next();
    }

    // 3. Collection (Aggregate) Interface
    public interface ITripCollection
    {
        IIterator<Trip> CreateIterator();
    }

    // 4. Concrete Collection (Hides the internal List<Trip>)
    public class DriverTripHistory : ITripCollection
    {
        private readonly List<Trip> _trips = new();

        public void AddTrip(Trip trip) => _trips.Add(trip);

        public IIterator<Trip> CreateIterator() => new TripHistoryIterator(_trips);

        // Nested Concrete Iterator
        private class TripHistoryIterator : IIterator<Trip>
        {
            private readonly List<Trip> _trips;
            private int _position = 0;

            public TripHistoryIterator(List<Trip> trips)
            {
                _trips = trips;
            }

            public bool HasNext() => _position < _trips.Count;

            public Trip Next()
            {
                if (!HasNext())
                    throw new InvalidOperationException("No more trips.");

                return _trips[_position++];
            }
        }
    }

    // 5. Runner
    public class Iterator_Design_Pattern
    {
        static void Main(string[] args)
        {
            var history = new DriverTripHistory();
            history.AddTrip(new Trip("T-101", "Cyber Hub -> Airport"));
            history.AddTrip(new Trip("T-102", "Airport -> Sector 29"));
            history.AddTrip(new Trip("T-103", "Sector 29 -> DLF Phase 3"));

            IIterator<Trip> iterator = history.CreateIterator();

            // Client has zero idea whether history uses a List, Array, or Tree!
            while (iterator.HasNext())
            {
                Trip trip = iterator.Next();
                Console.WriteLine($"{trip.TripId}: {trip.Route}");
            }
        }
    }
}