using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PipelineVang.Interfaces
{
    /// <summary>
    /// Interface for each Step in processing a POTF to implement.
    /// </summary>
    public interface IPotfProcessingStage
    {
        /// <summary>
        /// Process step each stage should implement.
        /// </summary>
        /// <param name="potfItem">POTF Item being processed.</param>
        /// <returns>Whether processing on stage was successful.</returns>
        bool Process(PotfItem potfItem);
    }
}
