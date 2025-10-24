using SistemaSAEP.Shared;
using System.Net.Http.Json;

namespace SistemaSAEP.Web.Services
{
    public class ProdutoService
    {
        private readonly HttpClient _httpClient;

        public ProdutoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Produto>> GetProdutos()
        {
            return await _httpClient.GetFromJsonAsync<List<Produto>>("api/produto");


        }

        public async Task<bool> AddProduto(Produto produto)
        {
            var resposta = await _httpClient.PostAsJsonAsync("api/produtos", produto);

            return resposta.IsSuccessStatusCode;
        }
    }
}
