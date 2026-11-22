namespace MoviesAPI.DTOs
{

    //Define just like a model (not logic)
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Length { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public Genre? Genre { get; set; }
        public List<Review> Reviews { get; set; } = new();

    }
}
