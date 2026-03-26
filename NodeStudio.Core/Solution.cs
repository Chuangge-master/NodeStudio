using NodeStudio.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace NodeStudio.Core
{
    public class Solution
    {
        public string Name { get; set; } = "默认";

        [JsonConverter(typeof(PolyListConverter<BaseNode>))]
        public List<BaseNode> Nodes { get; set; } = [];

        public List<Link> Links { get; set; } = [];
    }
}
