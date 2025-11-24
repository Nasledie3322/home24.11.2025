using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public class BookService(ApplicationDbContext context) : IBookService
{
    public async Task<Book> AddBook(Book book)
    {
        context.Books.Add(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<Book> UpdateBook(Book book)
    {
        context.Books.Update(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<int> DeleteBook(int id)
    {
        var book = await context.Books.FindAsync(id);
        context.Books.Remove(book);
        var i =  await context.SaveChangesAsync();
        return i;
    }

    public async Task<List<Book>> GetBooks()
    {
        return await context.Books.ToListAsync();
    }

    public async Task<Book> GetBookById(int id)
    {
        return await context.Books.FirstOrDefaultAsync(b => b.Id == id);
    }
}