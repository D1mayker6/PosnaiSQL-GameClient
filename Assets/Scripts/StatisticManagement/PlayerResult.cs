namespace StatisticManagement
{
    [System.Serializable]
    public class PlayerResult
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public int TimeGame { get; set; }
        public int AttemptsCount { get; set; } = 1;
        public int IdOption { get; set; }
        public int TimeLimit { get; set; }
        public bool IsPassed { get; set; }
    }
}