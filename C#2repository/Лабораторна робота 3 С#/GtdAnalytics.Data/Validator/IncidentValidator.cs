using System;
using GtdAnalytics.Data.Entities;

namespace GtdAnalytics.Data.Validator
{
    public static class IncidentValidator
    {
        public static void Validate(Incident incident)
        {
            if (incident.Year < 1970 || incident.Year > 2030)
                throw new InvalidOperationException("Некоректний рік інциденту.");

            if (incident.Month < 0 || incident.Month > 12 || incident.Day < 0 || incident.Day > 31)
                throw new InvalidOperationException("Некоректний місяць або день.");

            if (!incident.IsExtended && incident.ResolutionDate != null)
                throw new InvalidOperationException("Дата завершення вказується лише для тривалих інцидентів.");

            if (incident.KilledCount < 0 || incident.WoundedCount < 0)
                throw new InvalidOperationException("Кількість постраждалих не може бути від'ємною.");
        }
    }
}