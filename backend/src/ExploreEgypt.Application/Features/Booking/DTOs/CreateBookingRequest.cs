using System;
using System.Collections.Generic;
using System.Text;

namespace ExploreEgypt.Application.Features.Booking.DTOs
{
    public class CreateBookingRequest
    {
        public Guid DepartureId { get; set; }

        public int ParticipantCount { get; set; }
    }
}
