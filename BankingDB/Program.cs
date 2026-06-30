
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

var user1 = new User()
{
    FirstName = "Giorgi",
    LastName = "Chavchavadze",
    PersonalNumber = "90897921",
    RegistrationDate = DateTime.Now
};

var exists = context.Users.Any(u => u.PersonalNumber == user1.PersonalNumber);
if (!exists)
{
    context.Add(user1);
    context.SaveChanges();
}

var updatedUsers = context.Users.ToList();

Console.WriteLine("==========================");
foreach (var item in users)
{
    Console.WriteLine($"User:{item.FirstName } { item.LastName}");
}

var account1 = new BankAccount()
{
    AccountID = 1020304,
    AccountNumber="GE1245TVV412313",
    Balance=10250,
    Currency="GEL",
    PersonalNumber = "90897921",
};

var existsAcc = context.BankAccount.Any(b => b.PersonalNumber == account1.PersonalNumber);
if (!existsAcc)
{
    context.Add(account1);
    context.SaveChanges();
}

foreach (var user in updatedUsers)
{
    var account = context.BankAccount.FirstOrDefault(b => b.PersonalNumber == user.PersonalNumber);
    Console.WriteLine($"{user.FirstName} {user.LastName} - Balance: {account?.Balance}");
}

/*
var user11 = bankAccount.Where(x => x.PersonalNumber == "90897921").First();
user11.Balance += 1000;
context.SaveChanges();
*/

var newUser = new User()
{
    FirstName = "Lasha",
    LastName = "Gelovani",
    PersonalNumber = "000111000",
    RegistrationDate = DateTime.Now
};
/*=======================================
    ADDED AN ACCOUNT JUST DO DELETE IT
  =======================================
exists = context.Users.Any(u => u.PersonalNumber == newUser.PersonalNumber);
if (!exists)
{ 
    context.Add(newUser);
    context.SaveChanges();
}
updatedUsers = context.Users.ToList();
*/

//i will find a user using PersonalNumber:

var deleteUser = updatedUsers.Where(x => x.PersonalNumber == "000111000").First();
context.Remove(deleteUser);
context.SaveChanges();



