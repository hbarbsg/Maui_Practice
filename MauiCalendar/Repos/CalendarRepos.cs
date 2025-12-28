using System;
using System.Collections.Generic;
using System.Linq;
using MauiCalendar.Models;

namespace MauiCalendar.Repos
{
    public static class CalendarRepository
    {
        public static List<DayModel> GenerateMonthDays(int year, int month)
        {
            var currentDate = DateTime.Now;
            var firstDayOfMonth = new DateTime(year, month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

            var days = new List<DayModel>();

            // Dias do mês anterior
            int prevDays = ((int)firstDayOfMonth.DayOfWeek + 6) % 7;
            for (int i = prevDays; i > 0; i--)
            {
                var date = firstDayOfMonth.AddDays(-i);
                days.Add(new DayModel
                {
                    Date = date,
                    IsCurrentMonth = false,
                    IsToday = date.Date == currentDate.Date
                });
            }

            // Dias do mês atual
            for (var date = firstDayOfMonth; date <= lastDayOfMonth; date = date.AddDays(1))
            {
                days.Add(new DayModel
                {
                    Date = date,
                    IsCurrentMonth = true,
                    IsToday = date.Date == currentDate.Date
                });
            }

            // Dias do mês seguinte
            int nextDays = (7 - (int)lastDayOfMonth.DayOfWeek) % 7;
            for (int i = 1; i <= nextDays; i++)
            {
                var nextdate = lastDayOfMonth.AddDays(i);
                days.Add(new DayModel
                {
                    Date = nextdate,
                    IsCurrentMonth = false,
                    IsToday = nextdate.Date == currentDate.Date
                });
            }

            return days;
        }
    }
}