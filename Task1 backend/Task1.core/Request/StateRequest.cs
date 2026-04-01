using System;
using System.Collections.Generic;
using System.Text;

namespace Task1.core.Request
{
    public sealed  class StateRequest
    {
       public int id { get; set; }
        public required string name { get; set; }
        public required string code { get; set; }
        public bool isDelete { get; set; }
    }
}
