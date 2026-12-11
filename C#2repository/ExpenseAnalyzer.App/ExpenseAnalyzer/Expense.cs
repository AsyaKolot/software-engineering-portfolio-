namespace ExpenseAnalyzer
{
    
        public class Expense
        {
        private DateTime Date { get; }
        private string Category { get; }
        private string Description { get; }
        private decimal Amount { get; }

            public Expense(DateTime date, string category, string description, decimal amount)
            {
            Category = category;
            Description = description;
            Amount = amount;

                if (amount <= 0)
                    throw new ArgumentException("Сума витрати повинна бути більше 0!");

                Date = date;
                Category = string.IsNullOrWhiteSpace(category) ? "Інше" : category;
                Description = description;
                Amount = amount;
            }
        }
    }



