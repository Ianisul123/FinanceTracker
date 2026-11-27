using System;
using BLL;
using DAL;
using FinanceTracker.DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<ITransactionRepository>(_ => new TransactionRepository(connectionString));
builder.Services.AddScoped<IExpenseFilterRepository>(_ => new ExpenseFilterRepository(connectionString));
builder.Services.AddScoped<ITransactionService, TransactionService>();

builder.Services.AddScoped<ISubscriptionRepository>(_ => new SubscriptionRepository(connectionString));
builder.Services.AddScoped<IPaymentService, MockPaymentService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();

builder.Services.AddScoped<IAdminRepository>(_ => new AdminRepository(connectionString));
builder.Services.AddScoped<IAdminService, AdminService>();

builder.Services.AddScoped<ISavingsGoalRepository>(_ =>
    new SavingsGoalRepository(connectionString));
builder.Services.AddScoped<ISavingsGoalService, SavingsGoalService>();

builder.Services.AddScoped<IRecurringExpenseRepository>(_ =>
    new RecurringExpenseRepository(connectionString));
builder.Services.AddScoped<IRecurringExpenseService, RecurringExpenseService>();



var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapRazorPages();
app.Run();
