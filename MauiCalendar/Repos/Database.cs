using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SQLite;

namespace MauiCalendar.Repos
{
    public class DatabaseService
    {
        private readonly SQLiteConnection _db;
        private HashSet<string> _markedDaysCache;
        private DateTime _lastCacheUpdate = DateTime.MinValue;

        public DatabaseService()
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "calendar_marks.db3");
            _db = new SQLiteConnection(path);
            _db.CreateTable<CalendarMark>();
            RefreshMarkedDaysCache();
        }

        public void ToggleDayMark(DateTime date)
        {
            var dateKey = date.ToString("yyyy-MM-dd");
            var existing = _db.Table<CalendarMark>().FirstOrDefault(m => m.DateKey == dateKey);

            if (existing != null)
            {
                _db.Delete(existing);
            }
            else
            {
                _db.Insert(new CalendarMark { DateKey = dateKey });
            }

            RefreshMarkedDaysCache();
        }

        public HashSet<string> GetMarkedDays()
        {
            if ((DateTime.Now - _lastCacheUpdate).TotalMinutes > 5)
            {
                RefreshMarkedDaysCache();
            }
            return _markedDaysCache;
        }

        private void RefreshMarkedDaysCache()
        {
            _markedDaysCache = new HashSet<string>(
                _db.QueryScalars<string>("SELECT DateKey FROM CalendarMark")
            );
            _lastCacheUpdate = DateTime.Now;
        }
    }

    public class CalendarMark
    {
        [PrimaryKey]
        public string DateKey { get; set; } = string.Empty;
    }
}