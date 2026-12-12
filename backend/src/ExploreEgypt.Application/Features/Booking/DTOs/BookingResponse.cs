using ExploreEgypt.Domain.Entities.Booking;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExploreEgypt.Application.Features.Booking.DTOs
{
    public class BookingResponse
    {
       
        public Guid BookingId { get; set; }

        /// <summary>Identifier of the booked tour.</summary>
        public Guid TourId { get; set; }

        
        public Guid DepartureId { get; set; }

       
        public string TourTitle { get; set; } = string.Empty;

        /// <summary>Name of the traveler who owns this booking.</summary>
        public string TravelerName { get; set; } = string.Empty;

        /// <summary>Email address available to the traveler and the company managing this booking.</summary>
        public string TravelerEmail { get; set; } = string.Empty;

       
        public DateTime StartAt { get; set; }

       
        public DateTime EndAt { get; set; }

       
        public int ParticipantCount { get; set; }

        
        public decimal UnitPriceSnapshot { get; set; }

       
        public decimal TotalPriceSnapshot { get; set; }


        public string Currency { get; set; } = string.Empty;

       
        public BookingStatus Status { get; set; }

       
        public DateTime CreatedAt { get; set; }
    }
}
