
namespace BioExercise
{
    public class Movie
    {
        public string Title;
        public string Genre;
        public int AgeLimit;
        public int Duration;
        public void DisplayMovieInfo()
        {
            Console.WriteLine($"Filmtitel: {Title}, Genre: {Genre}, Åldersgräns: {AgeLimit}, Längd: {Duration} minuter");
        }
    }
}
