using System.Collections.ObjectModel;
using static MPowerKitCrash.MyCustomContentView;

namespace MPowerKitCrash
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        public CustomContentViewVM VM { get; set; }= new CustomContentViewVM();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            // Generate a large set of items to exercise virtualization
            for (int i = 1; i <= 5000; i++)
            {
                VM.Items.Add(new ItemVm
                {
                    Title = $"Item #{i}",
                    Subtitle = $"Subtext for item {i}"
                });
            }
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}
