using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADOtablesOperationsusingProcedure
{
    internal class Program
    {
        EmployeeService es;
        public Program()
        {
            es=new EmployeeService();
        }
        public void NewEmployee()
        {
            Console.WriteLine("Enter employee name");
            string name = Console.ReadLine();
            Console.WriteLine("Enter city");
            string ct = Console.ReadLine();
            Console.WriteLine("Enter email address");
            string email = Console.ReadLine();
            Console.WriteLine("Enter mobile number");
            string mobile = Console.ReadLine();
            Console.WriteLine("Enter designation");
            string des = Console.ReadLine();
            Console.WriteLine("Enter salary");
            float sal = (float)Convert.ToDouble(Console.ReadLine());
            Employee e = new Employee()
            {
                EmployeeName = name,
                City = ct,
                Designation = des,
                EmailAddress = email,
                MobileNumber = mobile,
                Salary = sal
            };
            string msg = es.AddEmployee(e);
            Console.WriteLine(msg);
        }
        public void ModifyEmployee()
        {
            Console.WriteLine("Enter employee id");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter employee name");
            string name = Console.ReadLine();
            Console.WriteLine("Enter city");
            string ct = Console.ReadLine();
            Console.WriteLine("Enter email address");
            string email = Console.ReadLine();
            Console.WriteLine("Enter mobile number");
            string mobile = Console.ReadLine();
            Console.WriteLine("Enter designation");
            string des = Console.ReadLine();
            Console.WriteLine("Enter salary");
            float sal = (float)Convert.ToDouble(Console.ReadLine());
            Employee e = new Employee()
            {
                EmployeeId=id,
                EmployeeName = name,
                City = ct,
                Designation = des,
                EmailAddress = email,
                MobileNumber = mobile,
                Salary = sal
            };
            string msg = es.UpdateEmployee(e);
            Console.WriteLine(msg);
        }
        public void RemoveEmployee()
        {
            Console.WriteLine("Enter employee id");
            int id = Convert.ToInt32(Console.ReadLine());
            string msg = es.DeleteEmployee(id);
            Console.WriteLine(msg);
        }
        public void FetchAllEmployees()
        {
            List<Employee> lst = es.GetEmployees();
            foreach(Employee e in lst)
            {
                Console.WriteLine($"{e.EmployeeId} {e.EmployeeName} {e.City} {e.EmailAddress} {e.MobileNumber} {e.Designation} {e.Salary}");
            }

        }
        public void FetchAEmployeeById()
        {
            Console.WriteLine("Enter employee id");
            int id = Convert.ToInt32(Console.ReadLine());
            Employee e = es.GetEmployee(id);
            Console.WriteLine($"{e.EmployeeId} {e.EmployeeName} {e.City} {e.EmailAddress} {e.MobileNumber} {e.Designation} {e.Salary}");
 

        }
        static void Main(string[] args)
        {
            Program p = new Program();
            int i = 1;
            while (i != 0)
            {
                Console.WriteLine("Enter Choice\n1.Add Employee\n2.Update Employee\n3.Delete Employee\n4.Get All Employees\n5.Get Employee By Id");
                int ch=Convert.ToInt32(Console.ReadLine());
                switch (ch)
                {
                    case 1:
                        {
                            p.NewEmployee();
                            break;
                        }
                    case 2:
                        {
                            p.ModifyEmployee();
                            break;
                        }
                    case 3:
                        {
                            p.RemoveEmployee();
                            break;
                        }
                    case 4:
                        {
                            p.FetchAllEmployees();
                            break;
                        }
                    case 5:
                        {
                            p.FetchAEmployeeById();
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Please enter the correct choice");
                            break;
                        }
                }
                Console.WriteLine("Do you want to continue?Yes(1)/No(0)");
                i=Convert.ToInt32(Console.ReadLine());
            }
        }
    }
}
