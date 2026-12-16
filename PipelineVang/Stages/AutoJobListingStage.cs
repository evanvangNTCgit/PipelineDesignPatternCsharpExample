using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PipelineVang.Interfaces;

namespace PipelineVang.Stages
{
    public class AutoJobListingStage : IPotfProcessingStage
    {
        public bool Process(PotfItem potfItem)
        {
            /*
             * Run AutoJobListing.
             */
            Thread.Sleep(150);
            return true;
        }
    }
}
