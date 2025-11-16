using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeRewardsApp
{
    public static class RewardService
    {
        public static string fun(Employee emp) => emp switch
        {
            { Department: "HR", Salary: >= 60000 } => $"{emp.Name} gets a Platinum Reward!",
            { Department: "HR" } => $"{emp.Name} gets a Silver Reward.",
            { Department: "IT", Salary: >= 80000 } => $"{emp.Name} gets a Gold Reward!",
            { Department: "IT", Salary: < 80000 } => $"{emp.Name} gets a Bronze Reward.",
            { Department: "Finance", Salary: > 70000 } => $"{emp.Name} gets a Gold Reward!",
            _ => $"{emp.Name} gets a participation certificate."
        };
        public static string GetBonus(Employee emp) => emp switch
        {
            ("Alice", _, _) => "Alice gets a leadership bonus.",
            (_, "IT", _) => "IT employees get 5% performance bonus.",
            (_, _, var salary) when salary > 90000 => "High performer bonus applied.",
            _ => "No bonus this time."
        };



    }
}
