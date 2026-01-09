namespace AnimeDetectiveKids.Pages
{
    public partial class CaseIntroPage : ContentPage
    {
        public CaseIntroPage()
        {
            InitializeComponent();
        }

        async void Solve_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new QuizPage());
        }
    }
}