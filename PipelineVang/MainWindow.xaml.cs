using System.Windows;
using PipelineVang.Stages;

namespace PipelineVang
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Pipeline _pipeLine;

        public MainWindow()
        {
            InitializeComponent();

            // Could move to constructor.
            this._pipeLine = new Pipeline();
            this._pipeLine.addStage(new ClaimStage());
            this._pipeLine.addStage(new DuplicateStage());
            this._pipeLine.addStage(new ValidationStage());
            this._pipeLine.addStage(new ConduitStage());
            this._pipeLine.addStage(new ToProductionStage());
            this._pipeLine.addStage(new AutoJobListingStage());
            this._pipeLine.addStage(new SQLiteStage());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Set Test to string.empty to see an example failure.
            PotfItem item = new PotfItem("Test", false, true);

            bool success = this._pipeLine.Execute(item);

            if (success)
            {
                MessageBox.Show($"Processed item successfull");
            }
            else
            {
                MessageBox.Show($"!Processed item failed!");
            }
        }
    }
}