using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using MauiCalendar.Models;
using MauiCalendar.Repos;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiCalendar.ViewModel
{
    public partial class CalendarViewModel : ObservableObject
    {
        private readonly DatabaseService _database;

        [ObservableProperty]
        private ObservableCollection<MonthModel> _months = new ObservableCollection<MonthModel>();



        [ObservableProperty]
        private int _currentPosition;

        public MonthModel CurrentMonth =>
            Months != null && CurrentPosition >= 0 && CurrentPosition < Months.Count
                ? Months[CurrentPosition]
                : null;

        public CalendarViewModel(DatabaseService database)
        {
            _database = database;
            LoadInitialMonths();
        }

        private void LoadInitialMonths()
        {
            // Carrega 3 meses: anterior, atual e próximo
            var today = DateTime.Now;
            Months.Add(CreateMonthModel(today.AddMonths(-1)));
            Months.Add(CreateMonthModel(today));
            Months.Add(CreateMonthModel(today.AddMonths(1)));

            CurrentPosition = 1; // Posição do mês atual
        }

        partial void OnCurrentPositionChanged(int value)
        {
            OnPropertyChanged(nameof(CurrentMonth));
            LoadMoreMonthsIfNeeded();
        }

        private void LoadMoreMonthsIfNeeded()
        {
            // Se estiver no último mês, carrega mais um à frente
            if (CurrentPosition == Months.Count - 1)
            {
                var nextMonth = CreateMonthModel(Months.Last().Date.AddMonths(1));
                Months.Add(nextMonth);
            }
            // Se estiver no primeiro mês, carrega mais um atrás
            else if (CurrentPosition == 0)
            {
                var prevMonth = CreateMonthModel(Months.First().Date.AddMonths(-1));
                Months.Insert(0, prevMonth);
                // Ajusta a posição para manter a visualização
                CurrentPosition = 1;
            }
        }

        private MonthModel CreateMonthModel(DateTime date)
        {
            var days = CalendarRepository.GenerateMonthDays(date.Year, date.Month);
            var markedDays = _database.GetMarkedDays();
            var dateFormat = "yyyy-MM-dd";

            foreach (var day in days)
            {
                day.IsMarked = markedDays.Contains(day.Date.ToString(dateFormat));
            }

            return new MonthModel
            {
                Date = date,
                Title = date.ToString("MMMM yyyy", CultureInfo.CreateSpecificCulture("pt-BR")),
                Days = new ObservableCollection<DayModel>(days)
            };
        }

        [RelayCommand]
        private void NextMonth()
        {
            if (CurrentPosition < Months.Count - 1)
            {
                CurrentPosition++;
            }
        }

        [RelayCommand]
        private void PreviousMonth()
        {
            if (CurrentPosition > 0)
            {
                CurrentPosition--;
            }
        }

        [RelayCommand]
        private void ToggleDayMark(DayModel day)
        {
            if (day == null || !day.IsCurrentMonth) return;

            _database.ToggleDayMark(day.Date);
            day.IsMarked = !day.IsMarked;

            var currentMonth = Months[CurrentPosition];
            var index = currentMonth.Days.IndexOf(day);
            if (index != -1)
            {
                currentMonth.Days[index] = day;
            }
        }
    }
}