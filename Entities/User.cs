namespace TesteApp.Entities
{
    public class User
    {
        public int Id { get; set; }  // chave primária
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }  // armazene hash da senha, nunca a senha em texto puro
        // Você pode adicionar outras propriedades, como Email, Role, etc.
    }
}