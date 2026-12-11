using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Genre
    {
        public string name { get; set; } = string.Empty;
        public override string ToString() => name;
    }
}
