using CRUDMVC.Models;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace CRUDMVC.Controllers
{
    public class EmployeeController : Controller
    {
        string conStr = ConfigurationManager.ConnectionStrings["mconn"].ConnectionString;

        public ActionResult Index()
        {
            List<Employee> list = GetEmployees();
            return View(list);
        }

        [HttpPost]
        public ActionResult Save(Employee emp)
        {
            SqlConnection con = new SqlConnection(conStr);

            string query = "";

            if (emp.Id == 0)
            {
                query = "INSERT INTO Employee(Name,Email,Salary) VALUES(@Name,@Email,@Salary)";
            }
            else
            {
                query = "UPDATE Employee SET Name=@Name,Email=@Email,Salary=@Salary WHERE Id=@Id";
            }

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Id", emp.Id);
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Email", emp.Email);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            SqlConnection con = new SqlConnection(conStr);

            SqlCommand cmd = new SqlCommand("DELETE FROM Employee WHERE Id=@Id", con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("Index");
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> list = new List<Employee>();

            SqlConnection con = new SqlConnection(conStr);

            SqlCommand cmd = new SqlCommand("SELECT * FROM Employee", con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Employee emp = new Employee();

                emp.Id = (int)dr["Id"];
                emp.Name = dr["Name"].ToString();
                emp.Email = dr["Email"].ToString();
                emp.Salary = (decimal)dr["Salary"];

                list.Add(emp);
            }

            con.Close();

            return list;
        }
    }
}