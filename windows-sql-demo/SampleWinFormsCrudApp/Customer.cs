using System;

namespace SampleWinFormsCrudApp
{
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }

        public override string ToString() => $"{FullName} ({Email})";
    }
}
