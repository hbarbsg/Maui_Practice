using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiCalendar.Models
{
    public class MonthModel
    {
        public DateTime Date { get; set; }
        public string Title { get; set; } = string.Empty; // Inicialize com valor padrão

        public string TitleUpper => Title.ToUpper(); 
        public ObservableCollection<DayModel> Days { get; set; } = new ObservableCollection<DayModel>(); // Inicialize
    }
}
