using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Year { get; set; }
        public int RuntimeMinutes { get; set; }
        public double Rating { get; set; }
        public int Votes { get; set; }
        public double? RevenueMillions { get; set; }
        public int? Metascore { get; set; }

        public Director? Director { get; set; }
        public List<Genre> Genres { get; set; } = new List<Genre>();
        public List<Actor> Actors { get; set; } = new List<Actor>();
    }
}
