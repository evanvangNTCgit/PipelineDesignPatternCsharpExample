using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PipelineVang.Interfaces;

namespace PipelineVang.Stages
{
    public class ConduitStage : IPotfProcessingStage
    {
        public bool Process(PotfItem potfItem)
        {
            /*
             * set up workbook paths.
             * 
             * run directory checks for job folder and application code.
             * 
             * Prepare the AP1 output.
             */

            Thread.Sleep(5000);

            // Verify ConDUIT output.

            return true;
        }
    }
}
