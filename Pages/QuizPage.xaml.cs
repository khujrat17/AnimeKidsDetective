namespace AnimeDetectiveKids.Pages
{

    public partial class QuizPage : ContentPage
    {
        public QuizPage()
        {
            InitializeComponent();
        }

        async void Correct(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SuccessPage());
        }
    }

}