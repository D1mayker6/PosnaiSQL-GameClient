     namespace StatisticManagement
    {
        [System.Serializable]
        public class Statistic
        {
            public string Name {get; set;}
        
            public string Surname {get; set;}
        
            public string Group {get; set;}
        
            public string TimeGame {get; set;}

            public int AttemptsCount { get; set; } = 1;
        
            public int IdOption { get; set; }
        }
    }