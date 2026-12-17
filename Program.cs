using System.Transactions;

namespace Task_3

{
    class Student
    {
        
        public int StudentId { get; set; }
        public string studentName { get; set; }
        public int Age { get; set; }

        List<Course> Courses { get; set; } = new List<Course>();


        public Student(string studentName, int Age, int id)
        {

            this.studentName = studentName;
            this.Age = Age;
            this.StudentId = id;
        }
        public bool Enroll(Course course)
        {

            Courses.Add(course);
            return true;


        }
        public bool IsEnrolled(int courseid)
        {
            foreach(Course course in Courses)
            {
                if(course.CourseId == courseid)
                {
                    return true;
                }
            }
            return false;

        }
        public string print_Details_Student()
        {
            return "Name: " +studentName + " ,Age: " + Age.ToString() + " ,id: " + StudentId.ToString();
        }
    }
    ////////////
    class Instructor
    {
        public int InstructorId { get; set; }
        public string InstructorName { get; set; }
        public string specialization { get; set; }

        public Instructor(int instructorId, string instructorName, string specialization)
        {
            this.InstructorId = instructorId;
            this.InstructorName = instructorName;
            this.specialization = specialization;
        }

        public string print_Details_Instructor()
        {

            return "Name: " + InstructorName + " ,specialization: " + specialization + " ,id: " + InstructorId.ToString();

        }



    }
    /////////////
    class Course
    {
        public int CourseId { get; set; }
        public string title { get; set; }
        public Instructor instructor { get; set; }

        public Course(int courseId, string title, Instructor instructor)
        {
            this.CourseId = courseId;
            this.title = title;
            this.instructor = instructor;
        }

        public string print_Details_Course()

        {

            return "Title: "+title + " ,CourseId: "+CourseId.ToString() + " ,IntructorName: " + instructor.InstructorName;

        }

    }
    //////////////////
    class StudentManger 
    {
        public List<Student> Students = new List<Student>();
        public List<Course> Courses = new List<Course>();
        public List<Instructor> instructors = new List<Instructor>();

        public bool AddStudent(Student student)
        {
            bool result = true;
            foreach (Student s in Students)
            {
                if (s.StudentId == student.StudentId)
                {
                    result = false;
                    break;
                }
                else
                {
                    result = true;

                }
            }
            if (result)
            {
                Students.Add(student);
            }
            return result;
        }
        ////////////
        public bool AddCourse(Course course)
        {
            bool result = false;
            foreach (Course c in Courses)
            {
                if (c.CourseId == course.CourseId)
                {
                    result = false;
                    break;
                }
                else
                {
                    result = true;
                }
            }
            if (result)
            {
                Courses.Add(course);
            }
            return result;
        }
        /////////
        public bool AddInstructor(Instructor Instructor)
        {
            bool result = false;
            foreach (Instructor i in instructors)
            {
                if (i.InstructorId == Instructor.InstructorId)
                {
                    result = false;
                    break;
                }
                else
                {
                    result = true;
                }
            }
            if (result)
            {
                instructors.Add(Instructor);
            }
            return result;
        }
        //////
        public Student FindStudent(int studentid)
        {

            foreach (Student student in Students)
            {
                if (student.StudentId == studentid)
                {
                    return student;

                }

            }
            return null;


        }
        //// 
        public Course FindCourse(int course_id) // search by id
        {

            foreach (Course course in Courses)
            {
                if (course.CourseId == course_id)
                {
                    return course;

                }

            }
            return null;

        }
        ////
        /// //////////////////////////////////////////////////////////////////////
        public Course Find_Course(string course_Name) //search by name
        {

            foreach (Course course in Courses)
            {
                if (course.title == course_Name)
                {
                    return course;

                }

            }
            return null;

        }

        /// //////////
        //////////////// 
        public Instructor FindInstructor(int Instructor_id)
        {
            
            foreach (Instructor instructor in instructors)
            {
                if (instructor.InstructorId == Instructor_id)
                {
                    return instructor;

                }
            }
            return null;

        }
        ////////
        public bool Enroll_Student_In_Course(int studentid, int courseid)
        {
            Student student = FindStudent(studentid);
            Course course = FindCourse(courseid);
            if (student != null && course != null)
            {
                student.Enroll(course);
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool Check_Enroll_Student_In_Course(int studentid, int courseid)
        {
            Student student = FindStudent(studentid);
            Course course = FindCourse(courseid);
            if (student != null && course != null)
            {

                return student.IsEnrolled(courseid);
            }
            
            
                return false;
            
        }
    }

    //////////////
    internal class Program
    {
        static void Main(string[] args)

        {
            StudentManger manger = new StudentManger();

            do
            {
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student by id ");
                Console.WriteLine("9. Find  Course by id ");
                Console.WriteLine("10. Return instructor name by course name"); /// (bonus 1)
                Console.WriteLine("11. check if the student enrolled in specific course "); /// (bonus 2)
                Console.WriteLine("12. Exit");
                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());


                ///////////// Add student
                if (choice == 1)
                {
                    Console.Write(" Enter Student_Name: ");
                    string name = Console.ReadLine();
                    Console.Write(" Enter Student_Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.Write(" Enter Student_Age: ");
                    int age = Convert.ToInt32(Console.ReadLine());
                    Student s = new Student(name, age, id);
                    
                    manger.AddStudent(s);
                    Console.WriteLine("Student added");
                }
                ///.....add instructor
                else if (choice == 2)
                {

                    Console.Write(" Enter Instructor_Name: ");
                    string name = Console.ReadLine();
                    Console.Write(" Enter Instructor_Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.Write(" Enter Instructor_specialization: ");
                    string specialization_ = Console.ReadLine();
                    Instructor I = new Instructor(id, name, specialization_);
                    I.InstructorName = name;
                    I.InstructorId = id;
                    I.specialization = specialization_;

                    // StudentManger I1 = new StudentManger();
                    manger.instructors.Add(I);
                    Console.WriteLine("Instructor added");
                }
                ////// Add Course
                else if (choice == 3)
                {

                    Console.Write(" Enter Course_Title: ");
                    string name = Console.ReadLine();
                    Console.Write(" Enter Course_Id: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.Write(" Enter Instructor_Name: ");
                    string name_instructor = Console.ReadLine();
                    Instructor In = null;
                    foreach (Instructor instructor in manger.instructors)
                    {
                        if (instructor.InstructorName.Contains(name_instructor))
                        {
                            In = instructor;
                            break;
                        }



                    }
                    if (In != null)
                    {
                        manger.Courses.Add(new Course(id, name, In));

                        Console.WriteLine("Course added");

                    }


                }
                // Enroll Student in Course
                else if (choice == 4)
                {
                    Console.Write("Enter StudentId: ");
                    int studentId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter CourseId: ");
                    int courseId = Convert.ToInt32(Console.ReadLine());

                    if (manger.Enroll_Student_In_Course(studentId, courseId))
                    {

                        Console.WriteLine("Student enrolled in course");
                    }
                    else
                    {
                        Console.WriteLine("Invalid");
                    }
                }
                ////////// ... show all students
                else if (choice == 5)
                {
                    if (manger.Students.Count != 0)
                    {
                        for (int i = 0; i < manger.Students.Count; i++)
                        {
                            Console.WriteLine(manger.Students[i].print_Details_Student());
                        }
                    }
                    else
                    {
                        Console.WriteLine("[] - List is empty");
                    }
                }
                ////// .... show all courses
                else if (choice == 6)
                {
                    if (manger.Courses.Count != 0)
                    {
                        for (int i = 0; i < manger.Courses.Count; i++)
                        {
                            Console.WriteLine(manger.Courses[i].print_Details_Course());
                        }
                    }
                    else
                    {
                        Console.WriteLine("[] - List is empty");
                    }

                }
                //// ...show all instructor
                else if (choice == 7)
                {
                    if (manger.instructors.Count != 0)
                    {
                        for (int i = 0; i < manger.instructors.Count; i++)
                        {
                            Console.WriteLine(manger.instructors[i].print_Details_Instructor());
                        }
                    }
                    else
                    {
                        Console.WriteLine("[] - List is empty");
                    }
                }
                ///// .... find the student by id or name
                else if (choice == 8)
                {

                    Console.Write("Enter Student_id: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Student s = manger.FindStudent(id);
                    if (s != null)
                    {
                        Console.WriteLine(s.print_Details_Student());
                    }
                    else
                    {
                        Console.WriteLine("Student not found");
                    }
                }
                //// .... find the course by id or name
                else if (choice == 9)
                {
                    Console.Write("Enter Course_id :");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Course c = manger.FindCourse(id);
                    if (c != null)
                    {
                        Console.WriteLine(c.print_Details_Course());
                    }
                    else
                    {
                        Console.WriteLine("Course not found");
                    }

                }
                /////////  Return instructor name by course name

                else if (choice == 10)  // (bouns 1)
                {
                    Console.Write("Enter Course_name :");
                    string name = Console.ReadLine();
                    Course c = manger.Find_Course(name);
                    if (c!=null)
                    {
                        Console.WriteLine($"InstructorName: { c.instructor.InstructorName}");


                    }
                    else
                    {
                        Console.WriteLine("Instrctor is Not listed");
                    }

                }
                ////////////////// check if the student enrolled in specific course 
                else if (choice == 11)  ///                           (bouns 2)             
                {
                    Console.Write("Enter Student_id: ");
                    int s_id = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Course_id: ");
                    int c_id = Convert.ToInt32(Console.ReadLine());
                   if(manger.Check_Enroll_Student_In_Course(s_id, c_id))
                    {

                        Console.WriteLine("Student is enrolled in this course");


                    }
                    else
                    {
                        Console.WriteLine("Student is not enrolled in this course");
                    }
                    
                }
                /////////////////
                else if (choice == 12)  /// Exit
                {
                    break;
                }



                Console.WriteLine();

            } while (true);
        }
    }
}
