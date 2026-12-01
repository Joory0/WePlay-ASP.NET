namespace WePlay.Models
{
    public class Match
    {
        public int MatchId { get; set; }

        public DateTime Date { get; set; }

        public string Time { get; set; } = "";

        public string Game { get; set; } = "";

        public string Team1 { get; set; } = "";

        public string Team2 { get; set; } = "";

        public Match()
        {
        }
    }
}