using System;

namespace TestWebAPI.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public int YearPublished { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;

        Book book = (Book)obj;
        if (this.Title != book.Title || this.Author != book.Author || this.YearPublished != book.YearPublished)
        {
            return false;
        }
        return true;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Title, Author, YearPublished);
    }
}
