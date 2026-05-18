using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace constructoroverloading
{
    class student
    {
         int sid;
         string sname;
         int sage;

        public student()
        {
             sid = 1;
             sname = "abc";
            sage = 23;

        }
        public student(int Sid)
        {
            sid = Sid;
            sname = "not provided";
            sage = 0;

        }
        public student(string Sname)
        {
            sname = Sname;
            sid = 0;
            sage = 0;
        }
        public student(int Sage,bool age)
        {
            sage = Sage;
            sname = "not provided";
            sid = 0;
        }
        public student(int Sid, string Sname, int Sage)
        {
            sid = Sid;
            sname = Sname;
            sage = Sage;
        }
        public void DisplayStudent()
        {
            Console.WriteLine("student id is:" + sid);
            Console.WriteLine("student name is:" + sname);
            Console.WriteLine("student age is:" + sage);
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                student std = new student();
                std.DisplayStudent();
                student s = new student(1);
                s.DisplayStudent();
                student stu = new student("siri");
                stu.DisplayStudent();
                student stu2 = new student(23);
                stu2.DisplayStudent();
                student stu3 = new student(1, "anu", 24);
                stu3.DisplayStudent();

            }
        }
    }
}

