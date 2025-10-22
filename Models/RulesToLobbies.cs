namespace CaravanAPI.Models
{
    public class RulesToLobbies
    {
        public int Id { get; set; }
        public int Value { get; set; }

        public Rule Rule { get; set; }
        public Lobby Lobby { get; set; }
    }
}
