using Twreed;

using (var db = new AppDbContext())
{
    db.Database.EnsureCreated();
    Console.WriteLine("Database and tables ensured.");

    // Test write: Insert a test user
    var testUser = new User { Name = "Test User", Email = "testuser@example.com" };
    db.Users.Add(testUser);
    try
    {
        db.SaveChanges();
        Console.WriteLine($"Test user written to database with Id: {testUser.Id}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to write to database: {ex.Message}");
    }
}

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
