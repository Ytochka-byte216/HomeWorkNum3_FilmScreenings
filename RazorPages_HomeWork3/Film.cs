using static System.Collections.Specialized.BitVector32;

namespace RazorPages_HomeWork3
{
    public class Film
    {
        public string Title { get; set; }
        public string Director { get; set; }
        public string Style { get; set; }
        public string BriefDescription { get; set; }
        public List<Session> Sessions { get; set; } = new List<Session>();

        public Film(string title, string director, string style, string briefDescription, List<Session> sessions)
        {
            Title = title;
            Director = director;
            Style = style;
            BriefDescription = briefDescription;
            Sessions = sessions ?? new List<Session>();
        }
        public class Session
        {
            public int Id { get; set; }
            public DateTime StartTime { get; set; }
            public int HallNumber { get; set; }
            public decimal Price { get; set; }

            public Session(DateTime startTime, int hallNumber, decimal price)
            {
                StartTime = startTime;
                HallNumber = hallNumber;
                Price = price;
            }

        }
    }
}
