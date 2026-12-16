using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PipelineVang.Interfaces;

namespace PipelineVang.Stages
{
    /// <summary>
    /// Maybe updates to SQLite does not needs its own stage?
    /// Thought it would make it more clear though.
    /// </summary>
    public class SQLiteStage : IPotfProcessingStage
    {
        public bool Process(PotfItem potfItem)
        {
            /*
             * Take the MODEL and insert its data into the SQLite JobsProcessed table.
             */

            Console.WriteLine(potfItem.JobType, potfItem.IsIgnored, potfItem.ToProduction);
            Thread.Sleep(200);
            return true;
        }
    }
}
