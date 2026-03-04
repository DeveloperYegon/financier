using Microsoft.AspNetCore.Mvc;
using FortuneFinanceApp.Models;
using System;

namespace FortuneFinanceApp.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(string id, string fname, string sname,
                                    string surname, string gender,
                                    string dob, double salary)
        {
            DateTime date = DateTime.ParseExact(dob, "dd-MM-yyyy", null);

            Employee emp_obj = new Employee(id, fname, sname, surname, gender, date, salary);

            ViewBag.EmployeeInfo = emp_obj.show_employee();
            ViewBag.Pension = PensionHelper.compute_pension(emp_obj);

            SaveToDatabase(emp_obj, ViewBag.Pension);

            return View("Result");
        }

        private void SaveToDatabase(Employee emp, double pension)
        {
            string conn = "server=localhost;user=root;password=;database=fortune_db;";
            using (var connection = new MySql.Data.MySqlClient.MySqlConnection(conn))
            {
                connection.Open();
                string query = "INSERT INTO employees VALUES (@id,@fn,@sn,@sur,@gen,@dob,@sal,@pen)";
                var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@id", emp.EmployeeID);
                cmd.Parameters.AddWithValue("@fn", emp.FirstName);
                cmd.Parameters.AddWithValue("@sn", emp.SecondName);
                cmd.Parameters.AddWithValue("@sur", emp.Surname);
                cmd.Parameters.AddWithValue("@gen", emp.Gender);
                cmd.Parameters.AddWithValue("@dob", emp.DateOfBirth);
                cmd.Parameters.AddWithValue("@sal", emp.MonthlyBasicSalary);
                cmd.Parameters.AddWithValue("@pen", pension);

                cmd.ExecuteNonQuery();
            }
        }
    }
}