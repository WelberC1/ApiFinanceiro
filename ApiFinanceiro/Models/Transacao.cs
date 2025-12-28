using ApiFinanceiro.Enums;

namespace ApiFinanceiro.Models
{
    public class Transacao
    {
        public int Id { get; set; }
        public int IdUsuarioTransacao { get; set; }
        public DateTime DataTransacao { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public decimal Valor { get; set; }
        public string Despesa { get; set; }
        public CategoriaTransacao Categoria { get; set; }
        public TipoTransacao TipoTransacao { get; set; }

    }
}
