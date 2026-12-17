using Microsoft.AspNetCore.Identity;

if (args.Length < 2 || string.IsNullOrWhiteSpace(args[0]) || string.IsNullOrWhiteSpace(args[1]))
{
    Console.Error.WriteLine("Uso: dotnet run -- <email> <contraseña>");
    Console.Error.WriteLine("   o: ./GenHash <email> <contraseña>");
    return 1;
}

string email = args[0].Trim();
string password = args[1];

var usuario = new Usuario { Email = email };
var hasher = new PasswordHasher<Usuario>();

string hash = hasher.HashPassword(usuario, password);

// Imprime únicamente el hash en stdout para facilitar su captura en scripts o SQL
Console.WriteLine(hash);
return 0;

public sealed class Usuario
{
    public string Email { get; set; } = string.Empty;
}
