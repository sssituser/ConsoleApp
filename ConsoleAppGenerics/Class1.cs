using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppGenerics
{
    internal class Class1
    {
        static void Main (string[] args)
        {
            Demo<int> d = new Demo<int>();
            d.Show(10);

            Demo<double> d1 = new Demo<double>();
            d1.Show(4.5);

            Demo<bool> d2 = new Demo<bool>();
            d2.Show(true);

            Demo<string> d3 = new Demo<string>();
            d3.Show("abc");

            Demo<Employee> d4 = new Demo<Employee>();
            Employee emp = new Employee() { EmployeeId=111,EmployeeName="abc",EmployeeSalary=5000};
            d4.Show(emp);

            Demo<Student> d5=new Demo<Student>();
            Student stu = new Student() { StudentId=123,StudentName="Raj",StudentMarks=60};
            d5.Show(stu);

            Demo<Product> d6 = new Demo<Product>();
            Product pr = new Product() { ProductId = 445,ProductName="lmn",ProductPrice=500 };
            d6.Show(pr);


        }
    }
}
