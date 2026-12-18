using System;

namespace ConsoleApp1.StatePattern
{
    // ==========================================
    // 1. State Interface (All possible actions)
    // ==========================================
    public interface ITripState
    {
        string Name { get; }
        void AssignDriver(Trip trip, string driverName);
        void StartTrip(Trip trip);
        void CompleteTrip(Trip trip);
        void CancelTrip(Trip trip);
    }

    // ==========================================
    // 2. Context Class (Delegates everything to _state)
    // ==========================================
    public class Trip
    {
        public string TripId { get; }
        public string? DriverName { get; set; }
        private ITripState _state;

        public Trip(string tripId)
        {
            TripId = tripId;
            _state = new RequestedState(); // Initial state
        }

        public string CurrentStateName => _state.Name;

        // Called by Concrete States to transition to the next state
        public void TransitionTo(ITripState nextState)
        {
            Console.WriteLine($"[Trip {TripId}] Transition: {_state.Name} -> {nextState.Name}");
            _state = nextState;
        }

        // Public actions simply delegate to the current state
        public void AssignDriver(string driverName) => _state.AssignDriver(this, driverName);
        public void StartTrip() => _state.StartTrip(this);
        public void CompleteTrip() => _state.CompleteTrip(this);
        public void CancelTrip() => _state.CancelTrip(this);
    }

    // ==========================================
    // 3. Concrete States
    // ==========================================
    public class RequestedState : ITripState
    {
        public string Name => "Requested";

        public void AssignDriver(Trip trip, string driverName)
        {
            trip.DriverName = driverName;
            Console.WriteLine($"Driver {driverName} assigned to {trip.TripId}.");
            trip.TransitionTo(new DriverAssignedState());
        }

        public void StartTrip(Trip trip)
            => throw new InvalidOperationException("Cannot start trip: no driver assigned yet.");

        public void CompleteTrip(Trip trip)
            => throw new InvalidOperationException("Cannot complete a trip that hasn't started.");

        public void CancelTrip(Trip trip)
        {
            Console.WriteLine($"Trip {trip.TripId} cancelled with no fee.");
            trip.TransitionTo(new CancelledState());
        }
    }

    public class DriverAssignedState : ITripState
    {
        public string Name => "DriverAssigned";

        public void AssignDriver(Trip trip, string driverName)
            => throw new InvalidOperationException($"Trip already has driver {trip.DriverName}.");

        public void StartTrip(Trip trip)
        {
            Console.WriteLine($"OTP verified! Trip {trip.TripId} started.");
            trip.TransitionTo(new InProgressState());
        }

        public void CompleteTrip(Trip trip)
            => throw new InvalidOperationException("Cannot complete trip before it starts.");

        public void CancelTrip(Trip trip)
        {
            Console.WriteLine($"Trip {trip.TripId} cancelled. Small cancellation fee may apply.");
            trip.TransitionTo(new CancelledState());
        }
    }

    public class InProgressState : ITripState
    {
        public string Name => "InProgress";

        public void AssignDriver(Trip trip, string driverName)
            => throw new InvalidOperationException("Cannot reassign driver mid-trip.");

        public void StartTrip(Trip trip)
            => throw new InvalidOperationException("Trip is already in progress.");

        public void CompleteTrip(Trip trip)
        {
            Console.WriteLine($"Trip {trip.TripId} reached destination! Calculating fare.");
            trip.TransitionTo(new CompletedState());
        }

        public void CancelTrip(Trip trip)
            => throw new InvalidOperationException("Cannot cancel a trip that is already in progress.");
    }

    public class CompletedState : ITripState
    {
        public string Name => "Completed";

        public void AssignDriver(Trip trip, string driverName)
            => throw new InvalidOperationException("Trip is already completed.");

        public void StartTrip(Trip trip)
            => throw new InvalidOperationException("Trip is already completed.");

        public void CompleteTrip(Trip trip)
            => throw new InvalidOperationException("Trip is already completed.");

        public void CancelTrip(Trip trip)
            => throw new InvalidOperationException("Cannot cancel a completed trip.");
    }

    public class CancelledState : ITripState
    {
        public string Name => "Cancelled";

        public void AssignDriver(Trip trip, string driverName)
            => throw new InvalidOperationException("Trip is cancelled.");

        public void StartTrip(Trip trip)
            => throw new InvalidOperationException("Trip is cancelled.");

        public void CompleteTrip(Trip trip)
            => throw new InvalidOperationException("Trip is cancelled.");

        public void CancelTrip(Trip trip)
            => throw new InvalidOperationException("Trip is already cancelled.");
    }

    // ==========================================
    // 4. Runner
    // ==========================================
    public class State_Design_Pattern
    {
        static void Main(string[] args)
        {
            var trip = new Trip("UBR-505");

            trip.AssignDriver("Vikram");
            trip.StartTrip();

            // Invalid action in InProgressState
            try
            {
                trip.CancelTrip();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"[Blocked] {ex.Message}");
            }

            trip.CompleteTrip();
        }
    }
}