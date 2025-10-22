namespace CaravanAPI.Models
{
    public class Player
    {

        public int Id { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public ICollection<Lobby> Lobbies { get; set; }
    }
}
