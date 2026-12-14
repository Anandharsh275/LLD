using System;

namespace ConsoleApp11
{
    // ==========================================
    // 1. Target Product (Immutable!)
    // ==========================================
    public sealed class TripRequest
    {
        // Get-only properties: once built, nobody can mutate this ride request
        public string Pickup { get; }
        public string Drop { get; }
        public string? PromoCode { get; }
        public string? ExtraStop { get; }
        public bool PetFriendly { get; }
        public bool ChildSeatRequired { get; }
        public DateTime? ScheduledTime { get; }

        // Private constructor: ONLY TripRequestBuilder can call this
        private TripRequest(TripRequestBuilder builder)
        {
            Pickup = builder.Pickup;
            Drop = builder.Drop;
            PromoCode = builder.PromoCode;
            ExtraStop = builder.ExtraStop;
            PetFriendly = builder.PetFriendly;
            ChildSeatRequired = builder.ChildSeatRequired;
            ScheduledTime = builder.ScheduledTime;
        }

        public override string ToString()
        {
            return $"Trip: {Pickup} -> {Drop} | " +
                   $"Promo: {PromoCode ?? "None"} | " +
                   $"Stop: {ExtraStop ?? "Direct"} | " +
                   $"PetFriendly: {PetFriendly} | " +
                   $"ChildSeat: {ChildSeatRequired} | " +
                   $"Scheduled: {ScheduledTime?.ToString("g") ?? "Now"}";
        }

        // ==========================================
        // 2. Nested Fluent Builder
        // ==========================================
        public class TripRequestBuilder
        {
            // Required fields
            public string Pickup { get; }
            public string Drop { get; }

            // Optional fields (with safe defaults)
            public string? PromoCode { get; private set; }
            public string? ExtraStop { get; private set; }
            public bool PetFriendly { get; private set; }
            public bool ChildSeatRequired { get; private set; }
            public DateTime? ScheduledTime { get; private set; }

            // Enforce mandatory fields in Builder constructor
            public TripRequestBuilder(string pickup, string drop)
            {
                if (string.IsNullOrWhiteSpace(pickup))
                    throw new ArgumentException("Pickup location is required.", nameof(pickup));
                if (string.IsNullOrWhiteSpace(drop))
                    throw new ArgumentException("Drop location is required.", nameof(drop));

                Pickup = pickup;
                Drop = drop;
            }

            // Fluent setter methods returning 'this' for method chaining
            public TripRequestBuilder WithPromoCode(string promoCode)
            {
                PromoCode = promoCode;
                return this;
            }

            public TripRequestBuilder WithExtraStop(string stopLocation)
            {
                ExtraStop = stopLocation;
                return this;
            }

            public TripRequestBuilder WithPetFriendly(bool isPetFriendly = true)
            {
                PetFriendly = isPetFriendly;
                return this;
            }

            public TripRequestBuilder WithChildSeat(bool required = true)
            {
                ChildSeatRequired = required;
                return this;
            }

            public TripRequestBuilder ScheduleAt(DateTime scheduledTime)
            {
                ScheduledTime = scheduledTime;
                return this;
            }

            // Final validation + object instantiation
            public TripRequest Build()
            {
                // Cross-field business validation before object creation
                if (Pickup.Equals(Drop, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Pickup and Drop locations cannot be the same.");

                if (ScheduledTime.HasValue && ScheduledTime.Value < DateTime.UtcNow)
                    throw new InvalidOperationException("Scheduled time cannot be in the past.");

                if (PetFriendly && ChildSeatRequired)
                    throw new InvalidOperationException("Cannot combine Pet-Friendly and Child-Seat options on the same ride.");

                return new TripRequest(this);
            }
        }
    }

    // ==========================================
    // 3. Runner
    // ==========================================
    public class Builder_Design_Pattern
    {
    
        static void Main(string[] args)
        {
            // Clean, self-documenting object construction
            TripRequest airportRide = new TripRequest.TripRequestBuilder("Cyber Hub", "IGI Airport T3")
                .WithPromoCode("FLYUBER50")
                .WithExtraStop("Ambience Mall")
                .WithPetFriendly()
                .Build();

            Console.WriteLine(airportRide);

            // Minimal ride with only required fields
            TripRequest quickRide = new TripRequest.TripRequestBuilder("Sector 29", "HUDA City Centre")
                .Build();

            Console.WriteLine(quickRide);
        }
    }
}