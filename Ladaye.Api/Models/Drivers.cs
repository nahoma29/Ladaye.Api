namespace Ladaye.Api.Models
{
    public class Driver
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string CarModel { get; set; } = string.Empty;

        public string LicensePlate { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;
    }
}