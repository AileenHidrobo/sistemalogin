using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.Usuario == "admin" && request.Password == "1234")
            {
                return Ok(new
                {
                    success = true,
                    nombreUsuario = request.Usuario,
                    mensaje = "Login exitoso"
                });
            }

            return Unauthorized(new
            {
                success = false,
                mensaje = "Usuario o contraseña incorrectos"
            });
        }

        [HttpGet("validar-sesion")]
        public IActionResult ValidarSesion([FromQuery] string usuario)
        {
            if (usuario == "admin")
            {
                return Ok(new
                {
                    success = true,
                    mensaje = "Sesión válida"
                });
            }

            return Unauthorized(new
            {
                success = false,
                mensaje = "Sesión inválida"
            });
        }
    }

    public class LoginRequest
    {
        public string Usuario { get; set; }
        public string Password { get; set; }
    }
}