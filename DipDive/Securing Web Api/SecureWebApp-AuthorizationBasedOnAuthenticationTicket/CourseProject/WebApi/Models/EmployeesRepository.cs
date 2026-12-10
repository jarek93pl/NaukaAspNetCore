using static System.Net.WebRequestMethods;

namespace WebApi.Models
{
    public class EmployeesRepository : IEmployeesRepository
    {
        private List<Employee> employees = new List<Employee>
        {
            new Employee(1, "John Doe", "Engineer", 60000, 1),
            new Employee(2, "Jane Smith", "Manager", 75000, 1),
            new Employee(3, "Sam Brown", "Technician", 50000, 1),
            new Employee(4, "Alice Johnson", "Analyst", 55000, 2),
            new Employee(5, "Bob Lee", "Developer", 65000, 2),
            new Employee(6, "Carol Wang", "Designer", 70000, 2),
            new Employee(7, "David Kim", "Support", 48000, 3),
            new Employee(8, "Eve Rogers", "Consultant", 72000, 3),
            new Employee(9, "Franklin Zhang", "Architect", 80000, 3),
            new Employee(10, "Grace Liu", "Coordinator", 53000, 1),
            new Employee(11, "Henry Thompson", "Specialist", 62000, 2),
            new Employee(12, "Isabelle Nguyen", "Technician", 57000, 3)
        };

        private readonly IDepartmentsRepository departmentsRepository;

        public EmployeesRepository(IDepartmentsRepository departmentsRepository)
        {
            this.departmentsRepository = departmentsRepository;
        }

        public List<Employee> GetEmployees(string? filter = null, int? departmentId = null)
        {
            foreach (Employee emp in employees)
            {
                emp.Department = departmentsRepository.GetDepartmentById(emp.DepartmentId);
            }

            if (departmentId.HasValue)
            {
                return employees.Where(x => x.DepartmentId == departmentId.Value).ToList();
            }
            else if (!string.IsNullOrWhiteSpace(filter))
            {
                return employees.Where(x => x.Name is not null && x.Name.ToLower().Contains(filter.ToLower())).ToList();
            }

            return employees;
        }

        public bool EmployeeExists(int id) => employees.Any(x => x.Id == id);

        public Employee? GetEmployeeById(int id)
        {
            return employees.FirstOrDefault(x => x.Id == id);
        }

        public void AddEmployee(Employee? employee)
        {
            if (employee is not null)
            {
                int maxId = employees.Max(x => x.Id);
                employee.Id = maxId + 1;
                employees.Add(employee);
            }
        }

        public bool UpdateEmployee(Employee? employee)
        {
            if (employee is not null)
            {
                var emp = employees.FirstOrDefault(x => x.Id == employee.Id);
                if (emp is not null)
                {
                    emp.Name = employee.Name;
                    emp.Position = employee.Position;
                    emp.Salary = employee.Salary;

                    return true;
                }
            }

            return false;
        }

        public bool DeleteEmployee(Employee? employee)
        {
            if (employee is not null)
            {
                employees.Remove(employee);
                return true;
            }

            return false;
        }
    }
}
