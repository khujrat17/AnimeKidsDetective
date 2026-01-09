namespace AnimeDetectiveKids.Pages
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
        }

        async void Start_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CaseIntroPage());
        }
    }
}