using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PipelineVang.Models
{
    public class PotfItem
    {
        public string JobType { get; set; }

        public bool IsIgnored { get; set; }

        public bool ToProduction { get; set; }

        public PotfItem(string jobType, bool isIgnored, bool toProduction)
        {
            this.JobType = jobType;
            this.IsIgnored = isIgnored;
            this.ToProduction = toProduction;
        }
    }
}
