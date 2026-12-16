using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PipelineVang.Interfaces;

namespace PipelineVang.Models
{
    public class Pipeline
    {
        public List<IPotfProcessingStage> stages = new();

        /// <summary>
        /// Adds an IPotfProcessing stage item to the pipeline
        /// Please ensure that each stage is added in the proper order.
        /// </summary>
        /// <param name="stage">Stage to add to the end of the pipeline.</param>
        /// <returns>Pipeline.</returns>
        public Pipeline addStage(IPotfProcessingStage stage)
        {
            stages.Add(stage);
            return this;
        }

        /// <summary>
        /// Executes a potf item through all of the stages.
        /// </summary>
        /// <param name="item">POTF item to process.</param>
        /// <returns>True if every stage went successfull. False if failed at one of the stages.</returns>
        public bool Execute(PotfItem item)
        {
            for(int i = 0; i < stages.Count; i++)
            {
                bool success = this.stages[i].Process(item);

                if (!success)
                {
                    // In real code could set the stage POTF stage has failed at.
                    return false;
                }
            }

            return true;
        }
    }
}
