using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PipelineVang.Interfaces;

namespace PipelineVang.Stages
{
    public class ValidationStage : IPotfProcessingStage
    {
        public bool Process(PotfItem potfItem)
        {
            if(potfItem.IsIgnored || string.IsNullOrWhiteSpace(potfItem.JobType))
            {
                return false;
            }

            return true;
        }
    }
}
