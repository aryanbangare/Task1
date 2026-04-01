using System;
using System.Collections.Generic;
using System.Text;

namespace Task1.core.Dtos
{
    public sealed class StateDto(int id, string name, string code)
    {
        public int id { get; set; } = id;
        public string name { get; set; } = name;
        public string code { get; set; } = code;
    
    }
}
