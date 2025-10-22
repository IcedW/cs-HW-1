namespace cs_HW_1
{
    class Student1
    {
        private string firstName = "Alex";
        private string middleName = "Middle";
        private string lastName = "Last";
        private DateTime birthday = new DateTime(2011, 12, 1);
        private string location = "Place";
        private string phoneNum = "1234567890";

        private List<int> tests = new List<int>();
        private List<int> coursework = new List<int>();
        private List<int> exams = new List<int>();

        public string FirstName
        {
            get => firstName;
            set => firstName = value;
        }
        public string MiddleName
        {
            get => middleName;
            set => middleName = value;
        }
        public string LastName
        {
            get => lastName;
            set => lastName = value;
        }
        public DateTime Birthday
        {
            get => birthday;
            set => birthday = value;
        }
        public string Location
        {
            get => location;
            set => location = value;
        }
        public string PhoneNum
        {
            get => phoneNum;
            set => phoneNum = value;
        }

        public List<int> Tests {
            get => tests;
        }
        public List<int> Coursework
        {
            get => coursework;
        }
        public List<int> Exams
        {
            get => exams;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Name: " + lastName + ", " + firstName + ", " + middleName);
            Console.WriteLine($"Birthday: " + birthday);
            Console.WriteLine($"Address: " + location);
            Console.WriteLine($"Phone: " + phoneNum);
            Console.WriteLine("Zaliki grades: " + string.Join(", ", tests));
            Console.WriteLine("Coursework grades: " + string.Join(", ", coursework));
            Console.WriteLine("Exam grades: " + string.Join(", ", exams));
        }

        public Student1()
        {
            firstName = "Alex";
            middleName = "Middle";
            lastName = "Last";
            birthday = new DateTime(2011, 12, 1);
            location = "Place";
            phoneNum = "1234567890";
            tests = new List<int>();
            coursework = new List<int>();
            exams = new List<int>();
        }

        public Student1(string firstName, string middleName, string lastName, DateTime birthday, string location, string phoneNum)
        {
            this.firstName = firstName;
            this.middleName = middleName;
            this.lastName = lastName;
            this.birthday = birthday;
            this.location = location;
            this.phoneNum = phoneNum;
            tests = new List<int>();
            coursework = new List<int>();
            exams = new List<int>();
        }
    }


    class PrivateTest
    {
        static void Main()
        {
            var s1 = new Student1("Alex", "Middle", "Last", new DateTime(2011, 12, 1), "Place", "1234567890");

            s1.Tests.AddRange(new[] { 10, 20, 30 });
            s1.Coursework.AddRange(new[] { 10, 20 });
            s1.Exams.AddRange(new[] { 10, 20, 30 });

            s1.ShowInfo();
        }
    }
}