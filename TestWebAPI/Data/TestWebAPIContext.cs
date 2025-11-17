using System;
using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;

namespace TestWebAPI.Data;

public class TestWebAPIContext(DbContextOptions<TestWebAPIContext> options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "To Kill a Mockingbird", Author = "Harper Lee", YearPublished = 1960 },
            new Book { Id = 2, Title = "1984", Author = "George Orwell", YearPublished = 1949 },
            new Book { Id = 3, Title = "Pride and Prejudice", Author = "Jane Austen", YearPublished = 1813 },
            new Book { Id = 4, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
            new Book { Id = 5, Title = "Moby-Dick", Author = "Herman Melville", YearPublished = 1851 },
            new Book { Id = 6, Title = "Brave New World", Author = "Aldous Huxley", YearPublished = 1932 },
            new Book { Id = 7, Title = "The Catcher in the Rye", Author = "J.D. Salinger", YearPublished = 1951 },
            new Book { Id = 8, Title = "The Hobbit", Author = "J.R.R. Tolkien", YearPublished = 1937 },
            new Book { Id = 9, Title = "Fahrenheit 451", Author = "Ray Bradbury", YearPublished = 1953 },
            new Book { Id = 10, Title = "Crime and Punishment", Author = "Fyodor Dostoevsky", YearPublished = 1866 }
        );
    }
}
