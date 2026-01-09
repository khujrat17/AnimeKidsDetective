using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeDetectiveKids.Models
{

    public class DetectiveCase
    {
        public string Title { get; set; }
        public string Story { get; set; }
        public QuizQuestion Question { get; set; }
    }

}
