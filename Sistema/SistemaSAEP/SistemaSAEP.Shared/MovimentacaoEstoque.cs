namespace SistemaSAEP.Shared
{
    public class MovimentacaoEstoque
    {
        public int Id { get; set; }
        public DateTime DataMovimentacao { get; set; }
        public string TipoMovimentacao { get; set; } //"Entrada" ou "Saída"
        public int Quantidade { get; set; }
        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }
        public int UsuarioId {  get; set; }
        public Usuario? Usuario { get; set; }
    }
}
