using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CalendriersAgents.API.Services.PublicHoliday
{
    public class PublicHolidayService : IPublicHolidayService
    {
        private readonly DBCalendrierAgentContext _context;

        public PublicHolidayService(DBCalendrierAgentContext context)
        {
            _context = context;
        }

        public async Task<List<PublicHolidayDto>> GetPublicHolidaysAsync(int IdCalendar)
        {
            return await _context.PublicHolidays
                .Where(h => h.IdCalendar == IdCalendar)
                .OrderBy(h => h.HolidayDate)
                .Select(h => new PublicHolidayDto
                {
                    IdPublicHoliday = h.IdPublicHoliday,
                    IdCalendar = h.IdCalendar,
                    HolidayName = h.HolidayName,
                    HolidayDate = h.HolidayDate,
                    IsWorkingDay = h.IsWorkingDay,
                    IsWeekEnd = h.IsWeekEnd
                })
                .ToListAsync();
        }

        public async Task<bool> GenerateBelgianHolidaysAsync(int IdCalendar)
        {
            var calendar = await _context.Calendars.FindAsync(IdCalendar);
            if (calendar == null)
                return false;

            var holidays = GenerateBelgianPublicHolidays(calendar.Year, IdCalendar);
            _context.PublicHolidays.AddRange(holidays);

            // Mise à jour du champ en base has_public_holidays
            calendar.HasPublicHolidays = true;
            _context.Calendars.Update(calendar);
            // Enregistrement des modifications
            await _context.SaveChangesAsync();
            return true;
        }

        private static List<CalendriersAgents.Core.Models.PublicHoliday> GenerateBelgianPublicHolidays(int year, int IdCalendar)
        {
            var easter = CalculateEasterSunday(year);

            // Liste brute des jours fériés
            var rawHolidays = new List<CalendriersAgents.Core.Models.PublicHoliday>
            {
                new() { IdCalendar = IdCalendar, HolidayName = "Jour de l'an", HolidayDate = new DateOnly(year, 1, 1) },
                new() { IdCalendar = IdCalendar, HolidayName = "Lundi de Pâques", HolidayDate = DateOnly.FromDateTime(easter.AddDays(1)) },
                new() { IdCalendar = IdCalendar, HolidayName = "Fête du Travail", HolidayDate = new DateOnly(year, 5, 1) },
                new() { IdCalendar = IdCalendar, HolidayName = "Ascension", HolidayDate = DateOnly.FromDateTime(easter.AddDays(39)) },
                new() { IdCalendar = IdCalendar, HolidayName = "Lundi de Pentecôte", HolidayDate = DateOnly.FromDateTime(easter.AddDays(50)) },
                new() { IdCalendar = IdCalendar, HolidayName = "Fête Nationale", HolidayDate = new DateOnly(year, 7, 21) },
                new() { IdCalendar = IdCalendar, HolidayName = "Assomption", HolidayDate = new DateOnly(year, 8, 15) },
                new() { IdCalendar = IdCalendar, HolidayName = "Toussaint", HolidayDate = new DateOnly(year, 11, 1) },
                new() { IdCalendar = IdCalendar, HolidayName = "Armistice", HolidayDate = new DateOnly(year, 11, 11) },
                new() { IdCalendar = IdCalendar, HolidayName = "Noël", HolidayDate = new DateOnly(year, 12, 25) }
            };

            // Compléter les propriétés IsWeekEnd et IsWorkingDay
            foreach (var holiday in rawHolidays)
            {
                var date = holiday.HolidayDate;
                var dayOfWeek = date.DayOfWeek;

                holiday.IsWeekEnd = (dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday);
                holiday.IsWorkingDay = !holiday.IsWeekEnd; // Tu peux adapter selon ta politique RH
            }
            return rawHolidays;
        }

        private static DateTime CalculateEasterSunday(int year)
        {
            int a = year % 19;
            int b = year / 100;
            int c = year % 100;
            int d = b / 4;
            int e = b % 4;
            int f = (b + 8) / 25;
            int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4;
            int k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
            int month = (h + l - 7 * m + 114) / 31;
            int day = ((h + l - 7 * m + 114) % 31) + 1;

            return new DateTime(year, month, day);
        }
    }
}
