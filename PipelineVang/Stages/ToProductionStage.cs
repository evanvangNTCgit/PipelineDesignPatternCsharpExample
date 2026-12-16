using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PipelineVang.Interfaces;

namespace PipelineVang.Stages
{
    public class ToProductionStage : IPotfProcessingStage
    {
        public bool Process(PotfItem potfItem)
        {
            if (potfItem.ToProduction)
            {
                // Make the production copies...
                Thread.Sleep(2000);
            }

            // Move to the completed folder.

            return true;
        }
    }
}
