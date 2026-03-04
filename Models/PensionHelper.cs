namespace FortuneFinanceApp.Models
{
    public static class PensionHelper
    {
        public static double compute_pension(Employee emp)
        {
            return emp.MonthlyBasicSalary * 0.05;
        }
    }
}