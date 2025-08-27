using System.Data.Common;
using System.Data.SqlClient;

class DataAccess
{

    

   

    DbConnection? conn = null;
    public DataAccess()
    {
        conn = new SqlConnection("Data Source=DESKTOP-MA549F0\\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;Connect Timeout=30;Encrypt=False;");
    }
    public void GetCategories() //Ilk olaraq Kategoriyalar gelir.
    {
        SqlDataReader? reader = null;
        try
        {
            using SqlCommand cmd = new SqlCommand("SELECT Id,Name FROM Categories", (SqlConnection)conn);

            reader = cmd.ExecuteReader();
            List<(int Id, string Name)> categories = new List<(int, string)>();
            while (reader.Read())
            {
                categories.Add(((int)reader["Id"], reader["Name"].ToString()!));
            }
            int selectedIndex = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();

                for (int i = 0; i < categories.Count; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("" + categories[i]);
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("" + categories[i]);
                        Console.ResetColor();
                    }
                }

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex == 0) ? categories.Count - 1 : selectedIndex - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex + 1) % categories.Count;
                }

            } while (key != ConsoleKey.Enter);
            int categoryId = categories[selectedIndex].Id;

            reader?.Close();
            GetAuthors(categoryId);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            reader?.Close();
        }
    }
    public void GetAuthors(int categoryId) // Istifadeci her hansi kategoriyani secdikden sonra bu kategoriyada olan Authors-lari ekrana cixartmaq lazimdir.

    {
        SqlDataReader? reader = null;
        try
        {
            using SqlCommand author = new SqlCommand($"SELECT DISTINCT a.Id, a.FirstName, a.LastName FROM Authors a INNER JOIN Books b ON a.Id = b.Id_Author  WHERE b.Id_Category = @CategoryId", (SqlConnection)conn);
            author.Parameters.AddWithValue("@CategoryId", categoryId);
            reader = author.ExecuteReader();
            List<(int Id, string Name)> authors = new List<(int, string)>();
            while (reader.Read())
            {
                authors.Add(((int)reader["Id"], $"{reader["FirstName"]} {reader["LastName"]}"));
            }
            reader.Close();
            int selectedIndex = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();
                for (int i = 0; i < authors.Count; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine($"{authors[i].Id}. {authors[i].Name}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"{authors[i].Id}. {authors[i].Name}");
                        Console.ResetColor();
                    }
                }
                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                    selectedIndex = (selectedIndex == 0) ? authors.Count - 1 : selectedIndex - 1;
                else if (key == ConsoleKey.DownArrow)
                    selectedIndex = (selectedIndex + 1) % authors.Count;

            } while (key != ConsoleKey.Enter);
            int authorId = authors[selectedIndex].Id;

            reader?.Close();
            GetBooks(categoryId, authorId);

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            reader?.Close();
        }
    }
    public void GetBooks(int categoryId, int authorId)
    {
        SqlDataReader? reader = null;
        try
        {
            using SqlCommand book = new SqlCommand($"SELECT b.Id, b.Name FROM Books b WHERE b.Id_Category = @CategoryId AND b.Id_Author = @AuthorId", (SqlConnection)conn);
            book.Parameters.AddWithValue("@CategoryId", categoryId);
            book.Parameters.AddWithValue("@AuthorId", authorId);
            reader = book.ExecuteReader();
            List<(int Id, string Title)> books = new List<(int, string)>();
            while (reader.Read())
            {
                books.Add(((int)reader["Id"], reader["Name"].ToString()!));
            }
            reader.Close();
            int selectedIndex = 0;
            ConsoleKey key;
            do
            {
                Console.Clear();
                for (int i = 0; i < books.Count; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine($"{books[i].Id}. {books[i].Title}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"{books[i].Id}. {books[i].Title}");
                        Console.ResetColor();
                    }
                }
                key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow)
                    selectedIndex = (selectedIndex == 0) ? books.Count - 1 : selectedIndex - 1;
                else if (key == ConsoleKey.DownArrow)
                    selectedIndex = (selectedIndex + 1) % books.Count;
            } while (key != ConsoleKey.Enter);
            int bookId = books[selectedIndex].Id;

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            reader?.Close();
        }
    }
    public void Run()
    {
        try
        {
            conn?.Open();
            GetCategories();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            conn?.Close();
        }
    }






}
	
class Program
{
    static void Main(string[] args)
    {
        var app = new DataAccess();
        app.Run();

    }
}
/*
Authors
Books
Categories


Ilk olaraq Kategoriyalar gelir.

Istifadeci her hansi kategoriyani secdikden sonra bu kategoriyada olan Authors-lari ekrana cixartmaq lazimdir.

Istifadeci Authors-uda secdikden sonra Books acilmalidir. Ancaq Fikir verilmeli hisse odurki kitablar Ilkin olaraq Secilen Kategoriya ya uygun gelmelidir.


Isitfadeci Sonluqda Kitabi secerek sile biler, hemcinin her hansi 1 deyisiklik ede biler. Edilen deyisiklikler DB-de de eks edilmelidir.
*/


