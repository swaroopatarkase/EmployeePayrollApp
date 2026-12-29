using Microsoft.Data.SqlClient;

class Program
{
    static string connectionString =
        "Server=localhost;Database=EmployeePayrollDB;Integrated Security=True;TrustServerCertificate=True;";

    static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== EMPLOYEE MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. View All Employees");
            Console.WriteLine("3. Search Employee");
            Console.WriteLine("4. Update Employee Salary");
            Console.WriteLine("5. Delete Employee");
            Console.WriteLine("6. Count Employees");
            Console.WriteLine("7. Exit");

            Console.Write("\nEnter your choice: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await AddEmployee();
                        break;

                    case "2":
                        await ViewEmployees();
                        break;

                    case "3":
                        await SearchEmployee();
                        break;

                    case "4":
                        await UpdateSalary();
                        break;

                    case "5":
                        await DeleteEmployee();
                        break;

                    case "6":
                        await CountEmployees();
                        break;

                    case "7":
                        Console.WriteLine("Thank you!");
                        return;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    static async Task AddEmployee()
    {
        Console.Write("Enter Employee Name: ");
        string name = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Employee name is required.");
            return;
        }

        Console.Write("Enter Salary: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal salary)
            || salary < 0)
        {
            Console.WriteLine("Enter a valid salary.");
            return;
        }

        using SqlConnection connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        string query = @"
            INSERT INTO dbo.Employees (EmployeeName, Salary)
            VALUES (@Name, @Salary)";

        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.Add("@Name", System.Data.SqlDbType.NVarChar, 100).Value = name;

        var salaryParameter = command.Parameters.Add(
            "@Salary", System.Data.SqlDbType.Decimal);

        salaryParameter.Precision = 18;
        salaryParameter.Scale = 2;
        salaryParameter.Value = salary;

        int rows = await command.ExecuteNonQueryAsync();

        Console.WriteLine(rows > 0
            ? "Employee Added Successfully!"
            : "Employee Not Added.");
    }

    static async Task ViewEmployees()
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        string query = @"
            SELECT EmployeeID, EmployeeName, Salary
            FROM dbo.Employees";

        using SqlCommand command = new SqlCommand(query, connection);
        using SqlDataReader reader = await command.ExecuteReaderAsync();

        Console.WriteLine("\n===== EMPLOYEE LIST =====");

        while (await reader.ReadAsync())
        {
            Console.WriteLine(
                $"ID: {reader["EmployeeID"]} | " +
                $"Name: {reader["EmployeeName"]} | " +
                $"Salary: {reader["Salary"]}");
        }
    }

    static async Task SearchEmployee()
    {
        Console.Write("Enter Employee ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Employee ID.");
            return;
        }

        using SqlConnection connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        string query = @"
            SELECT EmployeeID, EmployeeName, Salary
            FROM dbo.Employees
            WHERE EmployeeID = @ID";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.Add("@ID", System.Data.SqlDbType.Int).Value = id;

        using SqlDataReader reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            Console.WriteLine("Employee Found!");
            Console.WriteLine("ID: " + reader["EmployeeID"]);
            Console.WriteLine("Name: " + reader["EmployeeName"]);
            Console.WriteLine("Salary: " + reader["Salary"]);
        }
        else
        {
            Console.WriteLine("Employee Not Found!");
        }
    }

    static async Task UpdateSalary()
    {
        Console.Write("Enter Employee ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Employee ID.");
            return;
        }

        Console.Write("Enter New Salary: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal salary)
            || salary < 0)
        {
            Console.WriteLine("Enter a valid salary.");
            return;
        }

        using SqlConnection connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        string query = @"
            UPDATE dbo.Employees
            SET Salary = @Salary
            WHERE EmployeeID = @ID";

        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.Add("@ID", System.Data.SqlDbType.Int).Value = id;

        var salaryParameter = command.Parameters.Add(
            "@Salary", System.Data.SqlDbType.Decimal);

        salaryParameter.Precision = 18;
        salaryParameter.Scale = 2;
        salaryParameter.Value = salary;

        int rows = await command.ExecuteNonQueryAsync();

        Console.WriteLine(rows > 0
            ? "Salary Updated Successfully!"
            : "Employee Not Found!");
    }

    static async Task DeleteEmployee()
    {
        Console.Write("Enter Employee ID to delete: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Employee ID.");
            return;
        }

        Console.Write("Are you sure? Type YES to confirm: ");
        string confirmation = Console.ReadLine() ?? "";

        if (confirmation != "YES")
        {
            Console.WriteLine("Delete Cancelled.");
            return;
        }

        using SqlConnection connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        string query = @"
            DELETE FROM dbo.Employees
            WHERE EmployeeID = @ID";

        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.Add("@ID", System.Data.SqlDbType.Int).Value = id;

        int rows = await command.ExecuteNonQueryAsync();

        Console.WriteLine(rows > 0
            ? "Employee Deleted Successfully!"
            : "Employee Not Found!");
    }

    static async Task CountEmployees()
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        string query = "SELECT COUNT(*) FROM dbo.Employees";

        using SqlCommand command = new SqlCommand(query, connection);

        int count = Convert.ToInt32(
            await command.ExecuteScalarAsync());

        Console.WriteLine("Total Employees: " + count);
    }
}