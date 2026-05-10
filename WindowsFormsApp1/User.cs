using System.Collections.Generic;

namespace Puzzle15
{
    public class User
    {
        public string Name { get; set; }
        public string Password { get; set; }
        public int BestMoves { get; set; }
        public int BestTime { get; set; }
        public bool HasSavedGame { get; set; }
        public int SavedSize { get; set; }
        public int SavedMoves { get; set; }
        public int SavedTime { get; set; }
        public List<int> SavedBoard { get; set; } = new List<int>();
        public Dictionary<string, int> WinsPerSize { get; set; } = new Dictionary<string, int>();

        public User() { }

        public User(string name, string password)
        {
            Name = name;
            Password = password;
        }
    }
}