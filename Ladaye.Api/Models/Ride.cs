namespace Ladaye.Api.Models
{
    public class Ride
    {
        public int Id { get; set; }

        public int RiderId { get; set; }

        public int? DriverId { get; set; }

        public string PickupLocation { get; set; } = string.Empty;

        public string DropoffLocation { get; set; } = string.Empty;

        public string Status { get; set; } = "Requested";

        public DateTime RequestedAt { get; set; } = DateTime.Now;
    }
}
