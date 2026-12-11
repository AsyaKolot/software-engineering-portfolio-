using CsvHelper.Configuration;
using Domain.Entities;

namespace Data.Mappers
{
    public sealed class MovieMap : ClassMap<Movie>
    {
        public MovieMap()
        {
            Map(m => m.Id).Name("Rank");
            Map(m => m.Title).Name("Title");
            Map(m => m.Description).Name("Description");
            Map(m => m.Year).Name("Year");
            Map(m => m.RuntimeMinutes).Name("Runtime (Minutes)");
            Map(m => m.Rating).Name("Rating");
            Map(m => m.Votes).Name("Votes");
            Map(m => m.RevenueMillions).Name("Revenue (Millions)").Optional();
            Map(m => m.Metascore).Name("Metascore").Optional();
        }
    }
}