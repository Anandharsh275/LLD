using System;

namespace ConsoleApp1BuilderWithDirector
{
    // ==========================================
    // Stage Interfaces (Compile-Time Ordering)
    // ==========================================

    // Stage 1: Must set Pickup first
    public interface IPickupStep
    {
        IDropStep From(string pickup);
    }

    // Stage 2: Must set Drop second (Build() is hidden until this runs)
    public interface IDropStep
    {
        IOptionalStep To(string drop);
    }

    // Stage 3: Optional fields + Build() are unlocked
    public interface IOptionalStep
    {
        IOptionalStep WithPromoCode(string code);
        IOptionalStep WithExtraStop(string stopLocation);
        IOptionalStep WithPetFriendly(bool allowed = true);
        IOptionalStep WithChildSeat(bool required = true);
        IOptionalStep ScheduleAt(DateTime scheduledTime);
        TripRequest Build();
    }

    // ==========================================
    // Immutable Product Class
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

        private TripRequest(
            string pickup,
            string drop,
            string? promoCode,
            string? extraStop,
            bool petFriendly,
            bool childSeatRequired,
            DateTime? scheduledTime)
        {
            Pickup = pickup;
            Drop = drop;
            PromoCode = promoCode;
            ExtraStop = extraStop;
            PetFriendly = petFriendly;
            ChildSeatRequired = childSeatRequired;
            ScheduledTime = scheduledTime;
        }

        // Single static entry point returning Stage 1
        public static IPickupStep Create() => new StepBuilder();

        public override string ToString()
        {
            return $"Trip [{Pickup} -> {Drop}] | " +
                   $"Promo: {PromoCode ?? "None"} | " +
                   $"Stop: {ExtraStop ?? "Direct"} | " +
                   $"PetFriendly: {PetFriendly} | " +
                   $"ChildSeat: {ChildSeatRequired} | " +
                   $"Scheduled: {ScheduledTime?.ToString("g") ?? "Now"}";
        }

        // ==========================================
        // Private Step-Builder Implementation
        // ==========================================
        private sealed class StepBuilder : IPickupStep, IDropStep, IOptionalStep
        {
            private string _pickup = string.Empty;
            private string _drop = string.Empty;
            private string? _promoCode;
            private string? _extraStop;
            private bool _petFriendly;
            private bool _childSeatRequired;
            private DateTime? _scheduledTime;

            public IDropStep From(string pickup)
            {
                if (string.IsNullOrWhiteSpace(pickup))
                    throw new ArgumentException("Pickup location is required.", nameof(pickup));

                _pickup = pickup.Trim();
                return this; // Returns IDropStep -> exposes only To()
            }

            public IOptionalStep To(string drop)
            {
                if (string.IsNullOrWhiteSpace(drop))
                    throw new ArgumentException("Drop location is required.", nameof(drop));

                _drop = drop.Trim();
                return this; // Returns IOptionalStep -> exposes optional methods + Build()
            }

            public IOptionalStep WithPromoCode(string code)
            {
                _promoCode = code?.Trim();
                return this;
            }

            public IOptionalStep WithExtraStop(string stopLocation)
            {
                _extraStop = stopLocation?.Trim();
                return this;
            }

            public IOptionalStep WithPetFriendly(bool allowed = true)
            {
                _petFriendly = allowed;
                return this;
            }

            public IOptionalStep WithChildSeat(bool required = true)
            {
                _childSeatRequired = required;
                return this;
            }

            public IOptionalStep ScheduleAt(DateTime scheduledTime)
            {
                _scheduledTime = scheduledTime;
                return this;
            }

            public TripRequest Build()
            {
                if (_pickup.Equals(_drop, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Pickup and Drop locations cannot be the same.");

                if (_scheduledTime.HasValue && _scheduledTime.Value < DateTime.UtcNow)
                    throw new InvalidOperationException("Scheduled time cannot be in the past.");

                if (_petFriendly && _childSeatRequired)
                    throw new InvalidOperationException("Cannot combine Pet-Friendly and Child-Seat on one ride.");

                return new TripRequest(
                    _pickup,
                    _drop,
                    _promoCode,
                    _extraStop,
                    _petFriendly,
                    _childSeatRequired,
                    _scheduledTime);
            }
        }
    }

    // ==========================================
    // Console Runner
    // ==========================================
    internal class Builder_Pattern_Using_Step_Chain
    {
        static void Main(string[] args)
        {
            // 1. Minimal valid ride (only required steps)
            TripRequest basicRide = TripRequest.Create()
                .From("Sector 29")
                .To("HUDA City Centre")
                .Build();
            Console.WriteLine(basicRide);

            // 2. Full ride with chained optional steps in any order
            TripRequest airportRide = TripRequest.Create()
                .From("Cyber Hub")
                .To("IGI Airport T3")
                .WithExtraStop("Ambience Mall")
                .WithPromoCode("FLYUBER50")
                .ScheduleAt(DateTime.UtcNow.AddHours(2))
                .Build();
            Console.WriteLine(airportRide);

            // 3. Cross-field validation check
            try
            {
                TripRequest invalidRide = TripRequest.Create()
                    .From("MG Road")
                    .To("DLF Phase 3")
                    .WithPetFriendly()
                    .WithChildSeat()
                    .Build();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Validation caught: {ex.Message}");
            }
        }
    }
}