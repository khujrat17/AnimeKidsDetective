using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AnimeDetectiveKids.ViewModels
{
    public class HomeViewModel
    {
        public ICommand StartCommand { get; }

        public HomeViewModel(INavigation nav)
        {
            StartCommand = new Command(async () =>
            {
                await nav.PushAsync(new Pages.CaseIntroPage());
            });
        }
    }
}
