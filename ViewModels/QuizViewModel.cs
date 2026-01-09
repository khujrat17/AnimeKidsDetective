using System;
using AnimeDetectiveKids.Models;
using global::AnimeDetectiveKids.Models;
using System.Windows.Input;


namespace AnimeDetectiveKids.ViewModels
{


    public class QuizViewModel
    {
        public QuizQuestion Question { get; set; }
        public ICommand AnswerCommand { get; }

        INavigation _navigation;

        public QuizViewModel(INavigation nav)
        {
            _navigation = nav;

            Question = new QuizQuestion
            {
                QuestionText = "Which one is A?",
                Options = new List<string> { "Apple", "Ball", "Car" },
                CorrectIndex = 0
            };

            AnswerCommand = new Command<int>(async (index) =>
            {
                if (index == Question.CorrectIndex)
                    await _navigation.PushAsync(new Pages.SuccessPage());
            });
        }
    }

}
