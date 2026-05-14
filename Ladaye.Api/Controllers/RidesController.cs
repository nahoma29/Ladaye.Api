using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ladaye.Api.Data;
using Ladaye.Api.Models;

namespace Ladaye.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RidesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RidesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Ride>>> GetRides()
        {
            return await _context.Rides.ToListAsync();
        }

        [HttpPost("request")]
        public async Task<ActionResult<Ride>> RequestRide(Ride ride)
        {
            ride.Status = "Requested";
            ride.RequestedAt = DateTime.Now;

            _context.Rides.Add(ride);
            await _context.SaveChangesAsync();

            return Ok(ride);
        }
        // Accept a ride request
        [HttpPut("{rideId}/accept/{driverId}")]
        public async Task<ActionResult<Ride>> AcceptRide(int rideId, int driverId)
        {
            // Find the ride by ID
            var ride = await _context.Rides.FindAsync(rideId);

            // Check if the ride exists
            if (ride == null)
            {
                return NotFound("Ride not found.");
            }

            // Only requested rides can be accepted
            if (ride.Status != "Requested")
            {
                return BadRequest("Only requested rides can be accepted.");
            }

            // Find the driver by ID
            var driver = await _context.Drivers.FindAsync(driverId);

            // Check if driver exists
            if (driver == null)
            {
                return NotFound("Driver not found.");
            }

            // Make sure driver is available
            if (!driver.IsAvailable)
            {
                return BadRequest("Driver is not available.");
            }

            // Assign driver to ride
            ride.DriverId = driverId;

            // Update ride status
            ride.Status = "Accepted";

            // Driver becomes busy
            driver.IsAvailable = false;

            // Save changes
            await _context.SaveChangesAsync();

            // Return updated ride
            return Ok(ride);
        }
        // Complete a ride
        [HttpPut("{rideId}/complete")]
        public async Task<ActionResult<Ride>> CompleteRide(int rideId)
        {
            // Find the ride using ride ID
            var ride = await _context.Rides.FindAsync(rideId);

            // Check if the ride exists
            if (ride == null)
            {
                return NotFound("Ride not found.");
            }

            // Make sure the ride has been accepted first
            if (ride.Status != "Accepted")
            {
                return BadRequest("Only accepted rides can be completed.");
            }

            // Make sure the ride has a driver assigned
            if (ride.DriverId == null)
            {
                return BadRequest("Ride has no assigned driver.");
            }

            // Find the assigned driver
            var driver = await _context.Drivers.FindAsync(ride.DriverId);

            // Check if the driver exists
            if (driver == null)
            {
                return NotFound("Driver not found.");
            }

            // Mark the ride as completed
            ride.Status = "Completed";

            // Make the driver available again
            driver.IsAvailable = true;

            // Save changes to database
            await _context.SaveChangesAsync();

            // Return updated ride
            return Ok(ride);
        }
    }

    }
