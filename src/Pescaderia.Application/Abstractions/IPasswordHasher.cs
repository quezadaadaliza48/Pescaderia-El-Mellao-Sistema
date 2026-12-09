namespace Pescaderia.Application.Abstractions;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verificar(string hashAlmacenado, string password);
}
