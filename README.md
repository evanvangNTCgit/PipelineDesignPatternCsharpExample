Hello this is an example of the pipeline design pattern in C#.
I saw very few examples and articles of this pattern.

The pipeline design pattern allows you to add stages to a pipeline class.
Each stage is to implement a 'IProcessingStage' interface. At each stage also provide some sort of 'Process' or 'Execute' method.

You can then add these stages to the pipeline class in however order you need to and run execute. 
The pipeline will execute the stages in the order the stages were added.

This is similar to the chain or responsibility pattern so I would recommend checking that design pattern out as well.
