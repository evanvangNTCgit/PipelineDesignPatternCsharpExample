using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PipelineVang.Interfaces;

namespace PipelineVang.Stages
{
    public class ClaimStage : IPotfProcessingStage
    {
        /// <summary>
        /// For simplicity just return true.
        /// </summary>
        public bool Process(PotfItem potfItem)
        {
            Thread.Sleep(500);
            return true;
        }
    }
}
