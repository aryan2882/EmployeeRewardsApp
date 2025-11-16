namespace EmployeeRewardsApp
{
    public record Employee(string Name, string Department, double Salary);
    internal class Program
    {
        //public record Employee(string Name,string Department,double Salary);
        static void Main(string[] args)
        {
            var emp1 = new Employee("Alice", "HR", 65000);
            var emp2 = new Employee("Bob", "IT", 75000);
            var emp3 = new Employee("Charlie", "Finance", 90000);
            var emp4 = new Employee("David", "Sales", 50000);

            Employee[] employees = { emp1, emp2, emp3, emp4 };
            foreach (var emp in employees)
            {
                Console.WriteLine(RewardService.fun(emp));
            }
            Console.WriteLine("\nBonus");
            foreach(var emp in employees)
            {
                Console.WriteLine(RewardService.GetBonus(emp));
            }

        }
    }
}
