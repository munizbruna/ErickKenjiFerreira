using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaSAEP.Shared;
using SistemasSAEP.Api.Data;

namespace AuthController.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly SistemaDbContext _context;

        // O DbContext é injetado aqui via construtor
        public AuthController(SistemaDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Usuario loginRequest)
        {
            // 1. Busca o usuário no BANCO DE DADOS de forma assíncrona
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email.ToLower() == loginRequest.Email.ToLower());

            // 2. Verifica se o usuário existe e se a senha está correta
            // ATENÇÃO: Lembre-se que em produção a senha deve ser hasheada!
            if (usuario == null || usuario.Senha != loginRequest.Senha)
            {
                return Unauthorized("Email ou senha inválidos.");
            }

            // 3. Login bem-sucedido: retorna o nome do usuário
            return Ok(new { Nome = usuario.Nome });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Usuario registerRequest)
        {
            // 1. Verificar se o e-mail já está em uso
            // Usamos AnyAsync para uma verificação mais eficiente (retorna true/false)
            if (await _context.Usuarios.AnyAsync(u => u.Email.ToLower() == registerRequest.Email.ToLower()))
            {
                return BadRequest("Este e-mail já está em uso."); // Retorna 400 Bad Request
            }

            var novoUsuario = new Usuario
            {
                Nome = registerRequest.Nome,
                Email = registerRequest.Email,
                Senha = registerRequest.Senha
            };

            // 3. Adicionar o novo usuário ao context
            _context.Usuarios.Add(novoUsuario);

            // 4. Salvar as mudanças no banco de dados
            await _context.SaveChangesAsync();

            // 5. Retornar uma resposta de sucesso
            // Retornar o usuário criado (sem a senha) é uma boa prática.
            return CreatedAtAction(nameof(Register), new { id = novoUsuario.Id }, new { novoUsuario.Nome, novoUsuario.Email });
        }
    }
}
