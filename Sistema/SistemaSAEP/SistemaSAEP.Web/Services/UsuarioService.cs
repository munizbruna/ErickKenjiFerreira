using Microsoft.AspNetCore.Components;
using SistemaSAEP.Shared;
using System.Net.Http.Json;

namespace SistemaSAEP.Web.Services
{
    [Route("/")]

    public class UsuarioService
    {
        private readonly HttpClient _httpClient;

        public UsuarioService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Usuario>> GetUsuarios()
        {
            return await _httpClient.GetFromJsonAsync<List<Usuario>>("api/usuarios");
        }

        public async Task<bool> AddUsuario(Usuario usuario)
        {
            var resposta = await _httpClient.PostAsJsonAsync("api/usuarios", usuario);

            return resposta.IsSuccessStatusCode;
        }
    }
}
