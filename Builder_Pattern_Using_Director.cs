using System;

namespace ConsoleApp1
{
    // ==========================================
    // 1. Product (Immutable)
    // ==========================================
    public sealed class TripRequest
    {
        public string Pickup { get; }
        public string Drop { get; }
        public string? PromoCode { get; }
        public string? ExtraStop { get; }
        public bool PetFriendly { get; }
        public bool ChildSeatRequired { get; }
        public DateTime? ScheduledTime { get; }

        internal TripRequest(TripRequestBuilder builder)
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
            return $"Trip [{Pickup} -> {Drop}] | " +
                   $"Promo: {PromoCode ?? "None"} | " +
                   $"Stop: {ExtraStop ?? "Direct"} | " +
                   $"PetFriendly: {PetFriendly} | " +
                   $"ChildSeat: {ChildSeatRequired} | " +
                   $"Scheduled: {ScheduledTime?.ToString("g") ?? "Immediate"}";
        }
    }

    // ==========================================
    // 2. Builder Interface
    // ==========================================
    public interface ITripRequestBuilder
    {
        ITripRequestBuilder Reset(string pickup, string drop);
        ITripRequestBuilder WithPromoCode(string promoCode);
        ITripRequestBuilder WithExtraStop(string stopLocation);
        ITripRequestBuilder WithPetFriendly(bool isPetFriendly = true);
        ITripRequestBuilder WithChildSeat(bool required = true);
        ITripRequestBuilder ScheduleAt(DateTime scheduledTime);
        TripRequest Build();
    }

    // ==========================================
    // 3. Concrete Builder
    // ==========================================
    public class TripRequestBuilder : ITripRequestBuilder
    {
        public string Pickup { get; private set; } = string.Empty;
        public string Drop { get; private set; } = string.Empty;
        public string? PromoCode { get; private set; }
        public string? ExtraStop { get; private set; }
        public bool PetFriendly { get; private set; }
        public bool ChildSeatRequired { get; private set; }
        public DateTime? ScheduledTime { get; private set; }

        public TripRequestBuilder(string pickup, string drop)
        {
            Reset(pickup, drop);
        }

        // Allows reusing the same builder instance across multiple Director calls
        public ITripRequestBuilder Reset(string pickup, string drop)
        {
            if (string.IsNullOrWhiteSpace(pickup))
                throw new ArgumentException("Pickup is required.", nameof(pickup));
            if (string.IsNullOrWhiteSpace(drop))
                throw new ArgumentException("Drop is required.", nameof(drop));

            Pickup = pickup;
            Drop = drop;
            PromoCode = null;
            ExtraStop = null;
            PetFriendly = false;
            ChildSeatRequired = false;
            ScheduledTime = null;
            return this;
        }

        public ITripRequestBuilder WithPromoCode(string promoCode)
        {
            PromoCode = promoCode;
            return this;
        }

        public ITripRequestBuilder WithExtraStop(string stopLocation)
        {
            ExtraStop = stopLocation;
            return this;
        }

        public ITripRequestBuilder WithPetFriendly(bool isPetFriendly = true)
        {
            PetFriendly = isPetFriendly;
            return this;
        }

        public ITripRequestBuilder WithChildSeat(bool required = true)
        {
            ChildSeatRequired = required;
            return this;
        }

        public ITripRequestBuilder ScheduleAt(DateTime scheduledTime)
        {
            ScheduledTime = scheduledTime;
            return this;
        }

        public TripRequest Build()
        {
            if (Pickup.Equals(Drop, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Pickup and Drop cannot be the same.");

            if (ScheduledTime.HasValue && ScheduledTime.Value < DateTime.UtcNow)
                throw new InvalidOperationException("Scheduled time cannot be in the past.");

            if (PetFriendly && ChildSeatRequired)
                throw new InvalidOperationException("Cannot combine Pet-Friendly and Child-Seat on one ride.");

            return new TripRequest(this);
        }
    }

    // ==========================================
    // 4. Director (Encapsulates Pre-Defined Recipes)
    // ==========================================
    public class TripDirector
    {
        private readonly ITripRequestBuilder _builder;

        // Director depends ONLY on the interface, not the concrete builder
        public TripDirector(ITripRequestBuilder builder)
        {
            _builder = builder ?? throw new ArgumentNullException(nameof(builder));
        }

        // Recipe 1: Standard Airport Transfer (scheduled ahead + airport promo)
        public TripRequest ConstructAirportTransfer(string pickup, string terminal, DateTime flightDeparturePickup)
        {
            return _builder
                .Reset(pickup, terminal)
                .WithPromoCode("AIRPORT50")
                .ScheduleAt(flightDeparturePickup)
                .Build();
        }

        // Recipe 2: Family Outing (child seat + coffee/errand stop)
        public TripRequest ConstructFamilyRide(string pickup, string drop, string midwayStop)
        {
            return _builder
                .Reset(pickup, drop)
                .WithChildSeat(true)
                .WithExtraStop(midwayStop)
                .Build();
        }

        // Recipe 3: Pet Vet Visit
        public TripRequest ConstructPetVisitRide(string pickup, string vetClinic)
        {
            return _builder
                .Reset(pickup, vetClinic)
                .WithPetFriendly(true)
                .Build();
        }
    }

    // ==========================================
    // 5. Runner
    // ==========================================
    public class Builder_Pattern_Using_Director
    {
        static void Main(string[] args)
        {
            ITripRequestBuilder builder = new TripRequestBuilder("Init", "Init");
            var director = new TripDirector(builder);

            // 1. Client uses Director for standard, repeatable presets
            TripRequest airportTrip = director.ConstructAirportTransfer(
                "Cyber Hub",
                "IGI Airport T3",
                DateTime.UtcNow.AddHours(3));
            Console.WriteLine(airportTrip);

            TripRequest familyTrip = director.ConstructFamilyRide(
                "Sector 56",
                "Ambience Mall",
                "Galleria Market");
            Console.WriteLine(familyTrip);

            // 2. Client can STILL bypass the Director and use the Builder directly for custom one-offs
            TripRequest customTrip = builder
                .Reset("MG Road", "DLF Phase 3")
                .WithPromoCode("WEEKEND20")
                .Build();
            Console.WriteLine(customTrip);
        }
    }
}