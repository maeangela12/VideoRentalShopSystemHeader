namespace VideoRentalShopSystemHeader.Models
{
   
        public class Movies
        {
            public int MoviesId { get; set; }
            required
            public string Title   { get; set; }
            required
            public string Genre    { get; set; }
            required
            public int ReleaseYear   { get; set; }
            required
            public int RentalPrice  { get; set; }
            required
            public bool IsAvailable  { get; set; }
            required
            public string Description  { get; set; }
            required
            public string Director { get; set; }
            required
            public string Rating { get; set; }
            required
            public int DurationMinutes  { get; set; }
            public int DurationSeconds { get; set; }
        }
    }

