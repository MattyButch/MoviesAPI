using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MoviesAPI.DTOs
{
    public class Review
    {
        public int Id { get; set; }

        public int MovieId { get; set; }


        //public Movie Movie { get; set; } = null!;

        public string Description { get; set; } = string.Empty;

        public int Rating { get; set; } // 1-5 stars

        public bool IsPublished { get; set; } = false;

        public string CreatedBy { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public User? User { get; set; } = null!;

        


    }
}
