using System;
using BCrypt.Net;

class Program
{
    static void Main()
    {
        string password = "New12345";
        string hashed = BCrypt.Net.BCrypt.HashPassword(password);
        Console.WriteLine("Hash du mot de passe admin :");
        Console.WriteLine(hashed);
    }
}
