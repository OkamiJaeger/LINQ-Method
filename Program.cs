namespace LINQ_Method
{
    internal class Program
    {
        public class Student
        {
            public int StudentID { get; set; }
            public string StudentName { get; set; }
            public int Age { get; set; }
            public string Major { get; set; }
            public double Tuition { get; set; }
        }
        public class StudentClubs
        {
            public int StudentID { get; set; }
            public string ClubName { get; set; }
        }
        public class StudentGPA
        {
            public int StudentID { get; set; }
            public double GPA { get; set; }
        }

        static void Main(string[] args)
        {
            // Student collection
            IList<Student> studentList = new List<Student>() {
                new Student() { StudentID = 1, StudentName = "Frank Furter", Age = 55, Major="Hospitality", Tuition=3500.00} ,
                new Student() { StudentID = 2, StudentName = "Gina Host", Age = 21, Major="Hospitality", Tuition=4500.00 } ,
                new Student() { StudentID = 3, StudentName = "Cookie Crumb",  Age = 21, Major="CIT", Tuition=2500.00 } ,
                new Student() { StudentID = 4, StudentName = "Ima Script",  Age = 48, Major="CIT", Tuition=5500.00 } ,
                new Student() { StudentID = 5, StudentName = "Cora Coder",  Age = 35, Major="CIT", Tuition=1500.00 } ,
                new Student() { StudentID = 6, StudentName = "Ura Goodchild" , Age = 40, Major="Marketing", Tuition=500.00} ,
                new Student() { StudentID = 7, StudentName = "Take Mewith" , Age = 29, Major="Aerospace Engineering", Tuition=5500.00 }
            };
            // Student GPA Collection
            IList<StudentGPA> studentGPAList = new List<StudentGPA>() {
                new StudentGPA() { StudentID = 1,  GPA=4.0} ,
                new StudentGPA() { StudentID = 2,  GPA=3.5} ,
                new StudentGPA() { StudentID = 3,  GPA=2.0 } ,
                new StudentGPA() { StudentID = 4,  GPA=1.5 } ,
                new StudentGPA() { StudentID = 5,  GPA=4.0 } ,
                new StudentGPA() { StudentID = 6,  GPA=2.5} ,
                new StudentGPA() { StudentID = 7,  GPA=1.0 }
            };
            // Club collection
            IList<StudentClubs> studentClubList = new List<StudentClubs>() {
            new StudentClubs() {StudentID=1, ClubName="Photography" },
            new StudentClubs() {StudentID=1, ClubName="Game" },
            new StudentClubs() {StudentID=2, ClubName="Game" },
            new StudentClubs() {StudentID=5, ClubName="Photography" },
            new StudentClubs() {StudentID=6, ClubName="Game" },
            new StudentClubs() {StudentID=7, ClubName="Photography" },
            new StudentClubs() {StudentID=3, ClubName="PTK" },
            };

            // Group by GPA and display the ID
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Grouped by GPA");
            Console.ResetColor();

            var gpaID = studentGPAList.GroupBy(s => s.GPA);
            foreach (var group in gpaID)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"GPA: {group.Key}");
                Console.ResetColor();

                foreach (var s in group)
                {
                    Console.WriteLine($"ID: {s.StudentID}");
                }
            }

            // Sort by Club, then group, and then ID
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Grouped and sorted by Club");
            Console.ResetColor();

            var clubID = studentClubList.OrderBy(s => s.ClubName).GroupBy(s => s.ClubName);
            foreach (var club in clubID)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Group: {club.Key}");
                Console.ResetColor();

                foreach (var s in club)
                {
                    Console.WriteLine($"ID: {s.StudentID}");
                }
            }

            // Count GPA 2.5-4.0
            var count2bet4 = studentGPAList.Count(s => s.GPA >= 2.5 && s.GPA <= 4.0);

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Count of student between 2.5 and 4.0 GPA: {count2bet4}");
            Console.ResetColor();

            // Average tuition
            var tuitionAve = studentList.Average(s => s.Tuition);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Tuition Average: {tuitionAve}");
            Console.ResetColor();

            // Find student paying most, display name major and tuition
            var tuitionMost = studentList.Max(s => s.Tuition);

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Student paying the most in tuiton:");
            Console.ResetColor();
            foreach (var s in studentList)
            {
                if (s.Tuition == tuitionMost)
                {
                    Console.WriteLine($"{s.StudentName}, {s.Major}, ${s.Tuition}");
                }
            }

            // Join student list and student GPA list with student ID. Display Name, Major, GPA
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Students, Major, and GPA:");
            Console.ResetColor();
            var studentGPA = studentList.Join
                (
                    studentGPAList,
                    s => s.StudentID,
                    g => g.StudentID,
                    (s, g) => new { s.StudentName, s.Major, g.GPA }
                );
            foreach (var s in studentGPA)
            {
                Console.WriteLine($"{s.StudentName}, {s.Major}, {s.GPA}");
            }

            // Join student list and Club, Display Names those in Game Club
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Students in the Game CLub:");
            Console.ResetColor();
            var studentGameClub = studentList.Join
                (
                    studentClubList,
                    s => s.StudentID,
                    c => c.StudentID,
                    (s, c) => new { s.StudentName, c.ClubName }
                ).Where(joined => joined.ClubName == "Game");

            foreach (var s in studentGameClub)
            {
                Console.WriteLine(s.StudentName);
            }
        }
    }
}
