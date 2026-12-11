using System;
using Lab02.Domain.Entities;

namespace Lab02.Domain.Validation
{
    public static class BookingValidator
    {
        public static void Validate(Booking booking, Cabin cabin)
        {
            if (booking.CheckOutDate.Date <= booking.CheckInDate.Date)
            {
                throw new InvalidOperationException("Дата виїзду повинна бути пізнішою за дату заїзду.");
            }

            if (cabin.OperationalStatus == "Сушіння сауни")
            {
                throw new InvalidOperationException("Бронювання неможливе: будиночок закритий на сушіння сауни (SaunaDrying).");
            }

            if (cabin.OperationalStatus == "Прибирання")
            {
                throw new InvalidOperationException("Бронювання неможливе: у будиночку триває прибирання.");
            }
        }
    }
}