using System;
using System.Linq;
using Lab02.Domain.Entities;

namespace Lab02.Data.Seed
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Cabins.Any())
            {
                foreach (var c in context.Cabins)
                {
                    if (c.OperationalStatus == "Available") c.OperationalStatus = "Доступний";
                    else if (c.OperationalStatus == "SaunaDrying") c.OperationalStatus = "Сушіння сауни";
                    else if (c.OperationalStatus == "Cleaning") c.OperationalStatus = "Прибирання";

                    if (string.IsNullOrWhiteSpace(c.InventoryCard))
                    {
                        c.InventoryCard = "Постіль: 4 компл.; Посуд: на 6 осіб; Пледи: 4 шт.; Ліхтарі: 2 шт.; Мангал + решітка; Бойлер перевірено.";
                    }
                }
                foreach (var b in context.Bookings)
                {
                    if (b.Status == "Confirmed") b.Status = "Підтверджено";
                    else if (b.Status == "CheckedIn") b.Status = "Заселено";
                    else if (b.Status == "Completed") b.Status = "Завершено";
                    else if (b.Status == "Cancelled") b.Status = "Скасовано";
                }
                if (!context.StaffMembers.Any())
                {
                    SeedStaffAndTasks(context);
                }
                context.SaveChanges();
                return;
            }

            var cabin1 = new Cabin
            {
                Code = "B-01",
                Name = "Сосновий зруб",
                Capacity = 4,
                PricePerNight = 2500m,
                OperationalStatus = "Заброньовано",
                InventoryCard = "Постіль: 4 компл.; Посуд: на 4 особи; Пледи: 4 шт.; Ліхтарі: 2 шт.; Мангал №1 + решітка."
            };

            var cabin2 = new Cabin
            {
                Code = "B-02",
                Name = "Озерний котедж",
                Capacity = 6,
                PricePerNight = 3800m,
                OperationalStatus = "Сушіння сауни",
                InventoryCard = "Постіль: 6 компл.; Посуд: на 6 осіб; Рушники для сауни: 6 шт.; Ліхтарі: 3 шт.; Мангал №2."
            };

            var cabin3 = new Cabin
            {
                Code = "B-03",
                Name = "Лісова хатинка",
                Capacity = 2,
                PricePerNight = 1800m,
                OperationalStatus = "Прибирання",
                InventoryCard = "Постіль: 2 компл.; Посуд: на 2 особи; Пледи: 2 шт.; Ліхтар: 1 шт.; Чайний набір."
            };

            var cabin4 = new Cabin
            {
                Code = "B-04",
                Name = "Сімейний дуплекс",
                Capacity = 8,
                PricePerNight = 4500m,
                OperationalStatus = "Заброньовано",
                InventoryCard = "Постіль: 8 компл.; Посуд: на 8 осіб; Пледи: 8 шт.; Ліхтарі: 4 шт.; Мангал №4 + казан."
            };

            var cabin5 = new Cabin
            {
                Code = "B-05",
                Name = "Береговий бунгало",
                Capacity = 3,
                PricePerNight = 2200m,
                OperationalStatus = "Доступний",
                InventoryCard = "Постіль: 3 компл.; Посуд: на 4 особи; Пледи: 3 шт.; Ліхтарі: 2 шт.; Мангал №5."
            };

            context.Cabins.AddRange(cabin1, cabin2, cabin3, cabin4, cabin5);
            context.SaveChanges();

            var guest1 = new Guest
            {
                FullName = "Коваленко Олена Сергіївна",
                Phone = "+380671234567",
                DocumentNumber = "КМ458912"
            };

            var guest2 = new Guest
            {
                FullName = "Мельник Андрій Вікторович",
                Phone = "+380509876543",
                DocumentNumber = "СТ782341"
            };

            var guest3 = new Guest
            {
                FullName = "Шевченко Ірина Петрівна",
                Phone = "+380931112233",
                DocumentNumber = "АВ903411"
            };

            context.Guests.AddRange(guest1, guest2, guest3);
            context.SaveChanges();

            var booking1 = new Booking
            {
                CabinId = cabin1.Id,
                GuestId = guest1.Id,
                CheckInDate = DateTime.Today.AddDays(1),
                CheckOutDate = DateTime.Today.AddDays(4),
                PrepaymentAmount = 3000m,
                Status = "Підтверджено",
                SpecialRequests = "Дитяче ліжечко та ранній заїзд о 10:00"
            };

            var booking2 = new Booking
            {
                CabinId = cabin4.Id,
                GuestId = guest2.Id,
                CheckInDate = DateTime.Today,
                CheckOutDate = DateTime.Today.AddDays(3),
                PrepaymentAmount = 5000m,
                Status = "Заселено",
                SpecialRequests = "Пізня сауна на 21:00"
            };

            context.Bookings.AddRange(booking1, booking2);
            context.SaveChanges();

            var service1 = new AdditionalService
            {
                BookingId = booking2.Id,
                ServiceName = "Човен №3 + весла 3А-3B + рятувальні жилети 3-4",
                Price = 600m,
                IssuedAt = DateTime.Now.AddHours(-2),
                IsReturned = false
            };

            var service2 = new AdditionalService
            {
                BookingId = booking2.Id,
                ServiceName = "Сауна вечірня (2 год) + дрова",
                Price = 1200m,
                IssuedAt = DateTime.Now,
                IsReturned = true
            };

            context.AdditionalServices.AddRange(service1, service2);
            context.SaveChanges();

            SeedStaffAndTasks(context);
        }

        private static void SeedStaffAndTasks(AppDbContext context)
        {
            var staff1 = new StaffMember
            {
                FullName = "Бондаренко Наталія Іванівна",
                Role = "Хаускіпінг",
                Shift = "Ранкова",
                Status = "На зміні"
            };

            var staff2 = new StaffMember
            {
                FullName = "Ткаченко Сергій Миколайович",
                Role = "Технік",
                Shift = "Денна",
                Status = "На зміні"
            };

            var staff3 = new StaffMember
            {
                FullName = "Савченко Дмитро Олегович",
                Role = "Майстер прокату",
                Shift = "Денна",
                Status = "На зміні"
            };

            var staff4 = new StaffMember
            {
                FullName = "Лисенко Марина Василівна",
                Role = "Ресепшн",
                Shift = "Ранкова",
                Status = "На зміні"
            };

            var staff5 = new StaffMember
            {
                FullName = "Гриценко Олег Борисович",
                Role = "Охоронець",
                Shift = "Вечірня",
                Status = "Вихідний"
            };

            context.StaffMembers.AddRange(staff1, staff2, staff3, staff4, staff5);
            context.SaveChanges();

            var cabins = context.Cabins.OrderBy(c => c.Id).ToList();
            if (cabins.Count >= 3)
            {
                var task1 = new StaffTask
                {
                    StaffMemberId = staff1.Id,
                    CabinId = cabins[2].Id,
                    Description = "Турн-овер прибирання (45–60 хв) та поповнення чайного набору",
                    ScheduledTime = DateTime.Today.AddHours(12),
                    Status = "В роботі"
                };

                var task2 = new StaffTask
                {
                    StaffMemberId = staff2.Id,
                    CabinId = cabins[1].Id,
                    Description = "Контроль сушіння сауни, перевірка ТЕНу, бойлера та насосної",
                    ScheduledTime = DateTime.Today.AddHours(10),
                    Status = "В роботі"
                };

                var task3 = new StaffTask
                {
                    StaffMemberId = staff4.Id,
                    CabinId = cabins[0].Id,
                    Description = "Підготовка welcome-листа, ключ-мітки та перевірка стартових лічильників",
                    ScheduledTime = DateTime.Today.AddHours(9),
                    Status = "Виконано"
                };

                context.StaffTasks.AddRange(task1, task2, task3);
                context.SaveChanges();
            }
        }
    }
}