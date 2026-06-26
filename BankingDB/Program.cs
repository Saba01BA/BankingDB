/*
using BankingDB;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer("Server=localhost\\MSSQLSERVER01;Database=BankingDB;" +
    "Trusted_Connection=True;TrustServerCertificate=True")
    .Options;

using var context = new AppDbContext(options);

Console.WriteLine("Connected to database!");
var users = context.Users.ToList();
Console.WriteLine($"Users in DB: {users.Count}");

var bankAccount = context.BankAccount.ToList();
Console.WriteLine($"BankAccounts: {bankAccount.Count}");
foreach (var item in bankAccount)
{
    Console.WriteLine($"Balance in Account - {item.AccountID}: {item.Balance}");
}

*/