using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PipelineVang.Interfaces;

namespace PipelineVang.Stages
{
    public class DuplicateStage : IPotfProcessingStage
    {
        public bool Process(PotfItem potfItem)
        {
            // Check for a duplicate in the jobs folder.
            Thread.Sleep(100);
            return true;
        }
    }
}
