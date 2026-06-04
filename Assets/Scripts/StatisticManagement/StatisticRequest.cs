namespace StatisticManagement
{
    [System.Serializable]
    public class StatisticRequest
    {
        public string SpreadsheetUrl { get; set; }
        public PlayerResult Result { get; set; }
    }
}