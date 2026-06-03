namespace OperacionesBarcos.Api.Dtos;

public class AuthResponseDto
{
    public string Token { get; set; } = null!;
    public DateTime Expiration { get; set; }
    public int IdUsuario { get; set; }
    public string Email { get; set; } = null!;
    public string? Nombre { get; set; }
}
