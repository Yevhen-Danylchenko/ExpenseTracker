using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExpenseTracker.Models;
using System.Text.Json;

namespace ExpenseTracker.Services
{
    public class DataService
    {
        private readonly string usersFilePath;
        private readonly string expensesFilePath;
        private readonly string statisticsFilePath;
        private readonly string balanceFilePath;
        private readonly string categoriesFilePath;
        private readonly string incomeFilePath;

        public DataService()
        {
            var appDataPath = FileSystem.AppDataDirectory;
            usersFilePath = Path.Combine(appDataPath, "users.json");
            expensesFilePath = Path.Combine(appDataPath, "expenses.json");
            statisticsFilePath = Path.Combine(appDataPath, "statistics.json");
            balanceFilePath = Path.Combine(appDataPath, "balance.json");
            categoriesFilePath = Path.Combine(appDataPath, "categories.json");
            incomeFilePath = Path.Combine(appDataPath, "income.json");
        }

        // User Data Methods

        public async Task SaveUsersAsync(List<User> users)
        {
            var json = JsonSerializer.Serialize(users);
            await File.WriteAllTextAsync(usersFilePath, json);
        }

        public async Task<List<User>> LoadUsersAsync()
        {
            if (!File.Exists(usersFilePath))
            {
                return new List<User>();
            }
            var json = await File.ReadAllTextAsync(usersFilePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        public async Task<string?> GetUserNameAsync(string email)
        {
            var users = await LoadUsersAsync();
            var user = users.FirstOrDefault(u => u.Email == email);
            return user?.Username;
        }

        // Income Data Methods

        public async Task SaveIncomeAsync(List<Income> income)
        {
            var json = JsonSerializer.Serialize(income);
            await File.WriteAllTextAsync(incomeFilePath, json);
        }

        public async Task<List<Income>> LoadIncomeAsync()
        {
            if (!File.Exists(incomeFilePath))
            {
                return new List<Income>();
            }
            var json = await File.ReadAllTextAsync(incomeFilePath);
            return JsonSerializer.Deserialize<List<Income>>(json) ?? new List<Income>();
        }

        // Methods for Expenses

        public async Task SaveExpensesAsync(List<Expenses> expenses)
        {
            var json = JsonSerializer.Serialize(expenses);
            await File.WriteAllTextAsync(expensesFilePath, json);
        }

        public async Task<List<Expenses>> LoadExpensesAsync()
        {
            if (!File.Exists(expensesFilePath))
            {
                return new List<Expenses>();
            }
            var json = await File.ReadAllTextAsync(expensesFilePath);
            return JsonSerializer.Deserialize<List<Expenses>>(json) ?? new List<Expenses>();
        }

        // Methods for statistics

        public async Task SaveStatisticsAsync(Dictionary<string, decimal> statistics)
        {
            var json = JsonSerializer.Serialize(statistics);
            await File.WriteAllTextAsync(statisticsFilePath, json);
        }

        public async Task<Dictionary<string, decimal>> LoadStatisticsAsync()
        {
            if (!File.Exists(statisticsFilePath))
            {
                return new Dictionary<string, decimal>();
            }
            var json = await File.ReadAllTextAsync(statisticsFilePath);
            return JsonSerializer.Deserialize<Dictionary<string, decimal>>(json) ?? new Dictionary<string, decimal>();
        }

        // Methods for balance

        public async Task SaveBalanceAsync(decimal balance)
        {
            var json = JsonSerializer.Serialize(balance);
            await File.WriteAllTextAsync(balanceFilePath, json);
        }

        public async Task<decimal> LoadBalanceAsync()
        {
            if (!File.Exists(balanceFilePath))
            {
                return 0m;
            }
            var json = await File.ReadAllTextAsync(balanceFilePath);
            return JsonSerializer.Deserialize<decimal>(json);
        }

        // Methods for categories

        public async Task SaveCategoriesAsync(List<string> categories)
        {
            var json = JsonSerializer.Serialize(categories);
            await File.WriteAllTextAsync(categoriesFilePath, json);
        }

        public async Task<List<string>> LoadCategoriesAsync()
        {
            if (!File.Exists(categoriesFilePath))
            {
                return new List<string>();
            }
            var json = await File.ReadAllTextAsync(categoriesFilePath);
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }
    }
}
