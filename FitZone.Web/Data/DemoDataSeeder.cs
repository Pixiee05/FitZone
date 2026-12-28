using FitZone.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Data;

// Fills an EMPTY database with realistic sample data for demos and testing.
// - Runs once at start-up when "SeedDemoData": true in appsettings.json.
// - Does nothing if the database already has plans, members, trainers or classes,
//   so it never duplicates or overwrites real data.
// - All dates are relative to today, so classes are always upcoming and the
//   peak-hours chart always covers the last 30 days.
// To reset the demo: delete the database rows (or the database), then restart the app.
public static class DemoDataSeeder
{
    public static async Task SeedAsync(FitZoneDbContext context, ILogger logger)
    {
        if (await context.MembershipPlans.AnyAsync() || await context.Members.AnyAsync()
            || await context.Trainers.AnyAsync() || await context.TrainingClasses.AnyAsync())
        {
            logger.LogInformation("Demo data skipped: the database already contains data.");
            return;
        }

        var random = new Random(2026); // fixed seed: the same demo data every time
        var now = DateTime.Now;
        var today = DateTime.Today;

        // ---------------- Membership plans (4) ----------------
        var monthly = new MembershipPlan { PlanName = "Monthly", DurationMonths = 1, Price = 60m, Description = "Full gym access for one month." };
        var quarterly = new MembershipPlan { PlanName = "Quarterly", DurationMonths = 3, Price = 160m, Description = "Three months of gym access and group classes." };
        var semester = new MembershipPlan { PlanName = "Student Semester", DurationMonths = 6, Price = 250m, Description = "Discounted plan for students, covering one semester." };
        var annual = new MembershipPlan { PlanName = "Annual", DurationMonths = 12, Price = 500m, Description = "Best value: twelve months of full access." };
        context.MembershipPlans.AddRange(monthly, quarterly, semester, annual);

        // ---------------- Members (15: 12 Active, 2 Inactive, 1 Suspended) ----------------
        var memberData = new (string Name, string Email, string Phone, string Gender, int Age, string Status, MembershipPlan? Plan, int JoinedDaysAgo)[]
        {
            ("Ahmad Firdaus bin Ali",      "ahmad.firdaus@example.com", "012-3456781", "Male",   22, "Active",    semester,  120),
            ("Nur Aisyah binti Razak",     "nur.aisyah@example.com",    "013-2345672", "Female", 21, "Active",    semester,   95),
            ("Muhammad Haziq bin Rosli",   "haziq.rosli@example.com",   "011-23456783","Male",   23, "Active",    monthly,    70),
            ("Siti Nurhaliza binti Omar",  "siti.nurhaliza@example.com","019-3456784", "Female", 24, "Active",    quarterly, 150),
            ("Lim Wei Jie",                "lim.weijie@example.com",    "016-4567815", "Male",   22, "Active",    annual,    300),
            ("Tan Mei Ling",               "tan.meiling@example.com",   "017-5678126", "Female", 20, "Active",    semester,   80),
            ("Arjun a/l Suresh",           "arjun.suresh@example.com",  "012-6781237", "Male",   25, "Active",    quarterly, 200),
            ("Nurul Izzati binti Hassan",  "nurul.izzati@example.com",  "014-7812348", "Female", 22, "Active",    monthly,    45),
            ("Amirul Hakim bin Zainal",    "amirul.hakim@example.com",  "018-8123459", "Male",   21, "Active",    semester,  110),
            ("Wong Jia Hui",               "wong.jiahui@example.com",   "012-9234560", "Female", 23, "Active",    annual,    250),
            ("Hafiz bin Kamarudin",        "hafiz.kamarudin@example.com","013-1345671","Male",   26, "Active",    quarterly, 180),
            ("Priya a/p Raman",            "priya.raman@example.com",   "011-24567182","Female", 22, "Active",    monthly,    10),
            ("Danial Iskandar bin Yusof",  "danial.iskandar@example.com","019-4567893","Male",   24, "Inactive",  monthly,   320),
            ("Chong Kai Xuan",             "chong.kaixuan@example.com", "016-5678904", "Male",   23, "Inactive",  null,      280),
            ("Farah Nabila binti Ismail",  "farah.nabila@example.com",  "017-6789015", "Female", 22, "Suspended", quarterly, 210),
        };

        var members = memberData.Select(m => new Member
        {
            FullName = m.Name,
            Email = m.Email,
            PhoneNumber = m.Phone,
            Gender = m.Gender,
            DateOfBirth = today.AddYears(-m.Age).AddDays(-random.Next(0, 300)),
            JoinDate = today.AddDays(-m.JoinedDaysAgo),
            MembershipStatus = m.Status,
            MembershipPlan = m.Plan
        }).ToList();
        context.Members.AddRange(members);
        var activeMembers = members.Where(m => m.MembershipStatus == "Active").ToList();

        // ---------------- Trainers (5, sports specialisations) ----------------
        var faizal = new Trainer { FullName = "Faizal Rahman", Email = "faizal.rahman@example.com", PhoneNumber = "012-1112233", Specialization = "Strength & Conditioning" };
        var nadia = new Trainer { FullName = "Nadia Kamal", Email = "nadia.kamal@example.com", PhoneNumber = "013-2223344", Specialization = "Futsal Conditioning" };
        var jason = new Trainer { FullName = "Jason Lee", Email = "jason.lee@example.com", PhoneNumber = "016-3334455", Specialization = "Badminton Training" };
        var aina = new Trainer { FullName = "Aina Sofea", Email = "aina.sofea@example.com", PhoneNumber = "017-4445566", Specialization = "Yoga & Mobility" };
        var ravi = new Trainer { FullName = "Ravi Kumar", Email = "ravi.kumar@example.com", PhoneNumber = "019-5556677", Specialization = "HIIT & Athletics" };
        context.Trainers.AddRange(faizal, nadia, jason, aina, ravi);

        // ---------------- Training classes (12: 3 past, 9 upcoming) ----------------
        TrainingClass NewClass(string name, string description, int dayOffset, int hour, int minute, int duration, int capacity, string location, Trainer trainer) =>
            new()
            {
                ClassName = name,
                Description = description,
                ScheduleDateTime = today.AddDays(dayOffset).AddHours(hour).AddMinutes(minute),
                DurationMinutes = duration,
                Capacity = capacity,
                Location = location,
                Trainer = trainer
            };

        var classes = new List<TrainingClass>
        {
            // Past (bookings marked Attended)
            NewClass("Morning Strength Circuit", "Full-body circuit with free weights and machines.", -6, 7, 0, 60, 12, "Weights Area", faizal),
            NewClass("Futsal Speed & Agility", "Sprint, cone and change-of-direction drills for futsal players.", -4, 18, 0, 75, 16, "Futsal Court", nadia),
            NewClass("Badminton Footwork Drills", "Court movement and footwork patterns for faster rallies.", -2, 20, 0, 60, 10, "Badminton Hall", jason),

            // Upcoming
            NewClass("HIIT Burn 45", "45 minutes of high-intensity intervals. Small group.", 1, 18, 30, 45, 6, "Studio A", ravi),           // will be FULL
            NewClass("Yoga for Athletes", "Mobility and recovery for sports players.", 2, 7, 30, 60, 8, "Studio B", aina),                  // 2 slots left
            NewClass("Strength & Power", "Compound lifts to build strength for sport.", 3, 18, 0, 60, 15, "Weights Area", faizal),
            NewClass("Futsal Match Fitness", "Game-based conditioning for the inter-college futsal season.", 4, 20, 0, 90, 20, "Futsal Court", nadia),
            NewClass("Badminton Smash Clinic", "Technique and power for overhead smashes.", 5, 19, 0, 60, 12, "Badminton Hall", jason),
            NewClass("Athletics Sprint Training", "Starts, acceleration and sprint mechanics.", 7, 7, 0, 60, 15, "Running Track", ravi),
            NewClass("Core & Mobility", "Core strength and flexibility for injury prevention.", 9, 18, 0, 45, 15, "Studio B", aina),
            NewClass("Olympic Lifting Basics", "Introduction to the clean and the snatch, with coaching.", 11, 19, 0, 75, 10, "Weights Area", faizal),
            NewClass("Futsal Goalkeeper Session", "Reflexes, positioning and distribution for goalkeepers.", 13, 17, 0, 60, 8, "Futsal Court", nadia),
        };
        context.TrainingClasses.AddRange(classes);

        // ---------------- Class bookings (~36) ----------------
        // (class index, active bookings, cancelled bookings)
        var bookingPlan = new (int ClassIndex, int Active, int Cancelled)[]
        {
            (0, 4, 0), (1, 3, 1), (2, 3, 1),               // past: Attended / Cancelled
            (3, 6, 1),                                      // HIIT Burn 45: 6 of 6 -> FULL
            (4, 6, 0),                                      // Yoga for Athletes: 6 of 8 -> 2 slots left
            (5, 2, 0), (6, 3, 1), (7, 2, 0), (8, 1, 0), (9, 1, 0), (10, 1, 0)
        };

        var bookings = new List<ClassBooking>();
        foreach (var (classIndex, activeCount, cancelledCount) in bookingPlan)
        {
            var trainingClass = classes[classIndex];
            var isPast = trainingClass.ScheduleDateTime < now;
            var chosen = activeMembers
                .Where(m => m.JoinDate <= trainingClass.ScheduleDateTime.Date)
                .OrderBy(_ => random.Next())
                .Take(activeCount + cancelledCount)
                .ToList();

            for (var i = 0; i < chosen.Count; i++)
            {
                var bookingDate = isPast
                    ? trainingClass.ScheduleDateTime.AddDays(-random.Next(1, 5)).AddHours(-random.Next(1, 10))
                    : now.AddHours(-random.Next(1, 72));
                if (bookingDate < chosen[i].JoinDate) bookingDate = chosen[i].JoinDate.AddHours(9);

                bookings.Add(new ClassBooking
                {
                    Member = chosen[i],
                    TrainingClass = trainingClass,
                    BookingDate = bookingDate,
                    Status = i >= activeCount ? "Cancelled" : isPast ? "Attended" : "Booked"
                });
            }
        }
        context.ClassBookings.AddRange(bookings);

        // ---------------- Check-ins (~120 over the last 30 days) ----------------
        // Weighted by hour so the peak-hours chart shows a morning bump and an evening peak (6-9 pm)
        var hourWeights = new Dictionary<int, int>
        {
            [6] = 1, [7] = 3, [8] = 2, [12] = 1, [13] = 1, [16] = 1,
            [17] = 3, [18] = 5, [19] = 6, [20] = 5, [21] = 3, [22] = 1
        };
        var weightedHours = hourWeights.SelectMany(h => Enumerable.Repeat(h.Key, h.Value)).ToList();

        var attendances = new List<Attendance>();
        var usedDays = new HashSet<(Member Member, DateTime Day)>();

        // Past days (completed visits)
        var attempts = 0;
        while (attendances.Count < 115 && attempts++ < 5000)
        {
            var member = activeMembers[random.Next(activeMembers.Count)];
            var day = today.AddDays(-random.Next(1, 30));
            if (day < member.JoinDate || !usedDays.Add((member, day))) continue;

            var checkIn = day.AddHours(weightedHours[random.Next(weightedHours.Count)]).AddMinutes(random.Next(0, 60));
            attendances.Add(new Attendance
            {
                Member = member,
                CheckInTime = checkIn,
                CheckOutTime = checkIn.AddMinutes(random.Next(45, 121))
            });
        }

        // Today: three people currently in the gym (not checked out yet)
        var todayMembers = activeMembers.OrderBy(_ => random.Next()).ToList();
        foreach (var member in todayMembers.Take(3))
        {
            attendances.Add(new Attendance
            {
                Member = member,
                CheckInTime = now.AddMinutes(-random.Next(15, 80)),
                CheckOutTime = null
            });
        }

        // Today: up to three earlier visits that already checked out (only if enough of the day has passed)
        var earliest = today.AddHours(6);
        var latestCheckIn = now.AddHours(-2);
        if (latestCheckIn > earliest)
        {
            foreach (var member in todayMembers.Skip(3).Take(3))
            {
                var minutesRange = (int)(latestCheckIn - earliest).TotalMinutes;
                var checkIn = earliest.AddMinutes(random.Next(0, Math.Max(1, minutesRange)));
                attendances.Add(new Attendance
                {
                    Member = member,
                    CheckInTime = checkIn,
                    CheckOutTime = checkIn.AddMinutes(random.Next(45, 90))
                });
            }
        }
        context.Attendances.AddRange(attendances);

        await context.SaveChangesAsync();
        logger.LogInformation(
            "Demo data added: {Plans} plans, {Members} members, {Trainers} trainers, {Classes} classes, {Bookings} bookings, {CheckIns} check-ins.",
            4, members.Count, 5, classes.Count, bookings.Count, attendances.Count);
    }
}
