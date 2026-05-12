using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADOtablesOperationsusingProcedure
{
    public class EmployeeService
    {
        public string AddEmployee(Employee e)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(DbConnection.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_employee",con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@employee_name", e.EmployeeName);
                cmd.Parameters.AddWithValue("@city", e.City);
                cmd.Parameters.AddWithValue("@email_address", e.EmailAddress);
                cmd.Parameters.AddWithValue("@mobile_number", e.MobileNumber);
                cmd.Parameters.AddWithValue("@designation", e.Designation);
                cmd.Parameters.AddWithValue("@salary", e.Salary);
               cnt=cmd.ExecuteNonQuery();

            }
            if (cnt > 0)
            {
                return "Employee added Successfully";
            }
            else
            {
                return "Error!! Please try again";
            }
        }
        public string UpdateEmployee(Employee e)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(DbConnection.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_employee", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@employee_id", e.EmployeeId);
                cmd.Parameters.AddWithValue("@employee_name", e.EmployeeName);
                cmd.Parameters.AddWithValue("@city", e.City);
                cmd.Parameters.AddWithValue("@email_address", e.EmailAddress);
                cmd.Parameters.AddWithValue("@mobile_number", e.MobileNumber);
                cmd.Parameters.AddWithValue("@designation", e.Designation);
                cmd.Parameters.AddWithValue("@salary", e.Salary);
                cnt = cmd.ExecuteNonQuery();

            }
            if (cnt > 0)
            {
                return "Employee updated Successfully";
            }
            else
            {
                return "Error!! Please try again";
            }
        }
        public string DeleteEmployee(int id)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(DbConnection.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_employee", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@employee_id", id);
                cnt = cmd.ExecuteNonQuery();

            }
            if (cnt > 0)
            {
                return "Employee deleted Successfully";
            }
            else
            {
                return "Error!! Please try again";
            }
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> lst = new List<Employee>();
            using (SqlConnection con = new SqlConnection(DbConnection.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_employee", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    int eid = Convert.ToInt32(dr["employee_id"].ToString());
                    string ename = dr["employee_name"].ToString();
                    string ct = dr["city"].ToString();
                    string email = dr["email_address"].ToString();
                    string mobile = dr["mobile_number"].ToString();
                    string des = dr["designation"].ToString();
                    float sal = (float)Convert.ToDouble(dr["salary"].ToString());
                    Employee e = new Employee()
                    {
                        EmployeeId = eid,
                        EmployeeName = ename,
                        City = ct,
                        EmailAddress = email,
                        MobileNumber = mobile,
                        Designation = des,
                        Salary = sal
                    };
                    lst.Add(e);
                }
            }
            return lst;
        }

        public Employee  GetEmployee(int id)
        {
            Employee e = null;
            using (SqlConnection con = new SqlConnection(DbConnection.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_employee", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                cmd.Parameters.AddWithValue("@employee_id", id);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    int eid = Convert.ToInt32(dr["employee_id"].ToString());
                    string ename = dr["employee_name"].ToString();
                    string ct = dr["city"].ToString();
                    string email = dr["email_address"].ToString();
                    string mobile = dr["mobile_number"].ToString();
                    string des = dr["designation"].ToString();
                    float sal = (float)Convert.ToDouble(dr["salary"].ToString());
                    e = new Employee()
                    {
                        EmployeeId = eid,
                        EmployeeName = ename,
                        City = ct,
                        EmailAddress = email,
                        MobileNumber = mobile,
                        Designation = des,
                        Salary = sal
                    };
                  
                }
            }
            return e;
        }
    }
    }
