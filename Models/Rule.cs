namespace CaravanAPI.Models
{
    public enum RuleCategories
    {
        WinCnd,
        Deck,
        Misc
    }
    public class Rule
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public RuleCategories Category { get; set; }
        public int MaxValue { get; set; }
        public int Code { get; set; }
    }
}
