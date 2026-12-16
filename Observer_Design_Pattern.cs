using System;
using System.Collections.Generic;
/*
 * The Observer Design Pattern is a behavioral pattern that defines a one-to-many dependency between objects: when one object (the Subject / Publisher) 
 * changes its state, all registered dependents (Observers / Subscribers) are notified and updated automatically.In Uber SDE-1 Low-Level Design interviews, 
 * Observer is a top-tier pattern because it directly powers:Live Ride Tracking & Notifications: When a trip's status changes (DriverAssigned $\rightarrow$ Arrived
 * $\rightarrow$ Completed), the Rider App, Driver App, Billing Service, and Live Map Dashboard all react independently.Simplified Excel / Google Sheets:
 * When cell A1 changes its value, every formula cell that depends on A1 (like B1 = A1 + 10 and C1 = B1 * 2) automatically recalculates.Stage 1: 
 * The Problem (Without Observer)Suppose your Ride class needs to notify the Rider, the Driver, and the Billing System whenever its status changes:C#
 */
namespace ConsoleApp1
{
    // ==========================================
    // 1. Domain Event / State Payload
    // ==========================================
    public enum RideStatus
    {
        Requested,
        DriverAssigned,
        DriverArrived,
        InProgress,
        Completed,
        Cancelled
    }

    // ==========================================
    // 2. Observer Interface (Subscriber)
    // ==========================================
    public interface IRideObserver
    {
        void OnRideStatusChanged(string rideId, RideStatus newStatus);
    }

    // ==========================================
    // 3. Subject Interface (Publisher)
    // ==========================================
    public interface IRideSubject
    {
        void Subscribe(IRideObserver observer);
        void Unsubscribe(IRideObserver observer);
        void NotifyObservers();
    }

    // ==========================================
    // 4. Concrete Subject (Holds state + notifies)
    // ==========================================
    public class Ride : IRideSubject
    {
        public string RideId { get; }
        public RideStatus Status { get; private set; }

        private readonly List<IRideObserver> _observers = new();

        public Ride(string rideId)
        {
            RideId = rideId;
            Status = RideStatus.Requested;
        }

        public void Subscribe(IRideObserver observer)
        {
            if (observer == null) throw new ArgumentNullException(nameof(observer));
            if (!_observers.Contains(observer))
                _observers.Add(observer);
        }

        public void Unsubscribe(IRideObserver observer)
        {
            _observers.Remove(observer);
        }

        // State mutation automatically triggers broadcast
        public void SetStatus(RideStatus newStatus)
        {
            if (Status == newStatus) return;

            Console.WriteLine($"\n[Ride {RideId}] Status changed: {Status} -> {newStatus}");
            Status = newStatus;
            NotifyObservers();
        }

        public void NotifyObservers()
        {
            // Iterate over a snapshot (ToArray) so an observer unsubscribing mid-notification
            // doesn't throw InvalidOperationException (collection modified during enumeration)!
            foreach (var observer in _observers.ToArray())
            {
                observer.OnRideStatusChanged(RideId, Status);
            }
        }
    }

    // ==========================================
    // 5. Concrete Observers (Independent Reactions)
    // ==========================================
    public class RiderAppObserver : IRideObserver
    {
        private readonly string _riderName;
        public RiderAppObserver(string riderName) => _riderName = riderName;

        public void OnRideStatusChanged(string rideId, RideStatus newStatus)
        {
            Console.WriteLine($"  -> [Rider App - {_riderName}] Push Notification: Your ride {rideId} is now {newStatus}.");
        }
    }

    public class DriverAppObserver : IRideObserver
    {
        private readonly string _driverName;
        public DriverAppObserver(string driverName) => _driverName = driverName;

        public void OnRideStatusChanged(string rideId, RideStatus newStatus)
        {
            Console.WriteLine($"  -> [Driver App - {_driverName}] Screen Updated: Trip {rideId} -> {newStatus}.");
        }
    }

    public class BillingObserver : IRideObserver
    {
        public void OnRideStatusChanged(string rideId, RideStatus newStatus)
        {
            // Reacts ONLY when relevant!
            if (newStatus == RideStatus.Completed)
            {
                Console.WriteLine($"  -> [Billing Service] Trip {rideId} completed! Calculating fare & charging wallet.");
            }
        }
    }

    // ==========================================
    // 6. Runner
    // ==========================================
    public class Observer_Design_Pattern
    {
        static void Main(string[] args)
        {
            var ride = new Ride("UBR-901");

            var riderAlert = new RiderAppObserver("Aarav");
            var driverAlert = new DriverAppObserver("Vikram");
            var billing = new BillingObserver();

            // Attach subscribers
            ride.Subscribe(riderAlert);
            ride.Subscribe(driverAlert);
            ride.Subscribe(billing);

            ride.SetStatus(RideStatus.DriverAssigned);
            ride.SetStatus(RideStatus.InProgress);

            // Runtime unsubscribe: Driver logs off notifications or temporary tracker leaves
            ride.Unsubscribe(driverAlert);

            ride.SetStatus(RideStatus.Completed);
        }
    }
}