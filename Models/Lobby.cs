namespace CaravanAPI.Models
{

    public class Lobby
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ClosedAt { get; set; }

        public Player Creator;
        public Player Guest;
    }
}
