using System;
using System.Collections.Generic;
using System.Text;

namespace ExploreEgypt.Application.Features.Companies.DTOs
{
    public class CompanyResult
    {
       
        public bool Succeeded { get; set; }
        public Guid? CompanyId { get; set; }
        public string Message { get; set; } = string.Empty;

        public IList<string> Errors { get; set; } = new List<string>();


    }
}
