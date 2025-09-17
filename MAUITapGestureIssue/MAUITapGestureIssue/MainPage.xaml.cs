namespace MAUITapGestureIssue
{
    using Syncfusion.Maui.Toolkit.Internals;
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
       
    }

    public class CustomControl : Grid, ITapGestureListener, ITouchListener
    {
        public CustomControl()
        {
            this.AddTouchListener(this);
            this.AddGestureListener(this);
            var customLayout = new CustomLayout();
            this.Children.Add(customLayout);
        }

        protected override Size ArrangeOverride(Rect bounds)
        {
            return base.ArrangeOverride(bounds);
        }

        protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
        {
            return new Size(100, 100);
        }

        void ITouchListener.OnTouch(Syncfusion.Maui.Toolkit.Internals.PointerEventArgs e)
        {

        }

        public async void OnTap(TapEventArgs e)
        {
            await ShowInformationDialog("Custom Control Tap", "");
        }

        private async Task ShowInformationDialog(string title, string message)
        {
            var page = App.Current?.Windows.FirstOrDefault()?.Page;
            if (page != null)
            {
                await page.DisplayAlert(title, message, "OK");
            }
        }
    }

    public class CustomLayout : Border, ITapGestureListener, ITouchListener
    {
        public CustomLayout()
        {
            this.Background = Brush.LightGreen;
            this.AddTouchListener(this);
            this.AddGestureListener(this);
        }

        protected override Size ArrangeOverride(Rect bounds)
        {
            return base.ArrangeOverride(bounds);
        }

        protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
        {
            return new Size(100, 100);
        }

        void ITouchListener.OnTouch(Syncfusion.Maui.Toolkit.Internals.PointerEventArgs e)
        {

        }

        public async void OnTap(TapEventArgs e)
        {
            await ShowInformationDialog("Custom Layout Tap", "");
        }

        private async Task ShowInformationDialog(string title, string message)
        {
            var page = App.Current?.Windows.FirstOrDefault()?.Page;
            if (page != null)
            {
                await page.DisplayAlert(title, message, "OK");
            }
        }
    }
}
