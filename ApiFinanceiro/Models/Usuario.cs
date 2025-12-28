namespace ApiFinanceiro.Models
{
    public class Usuario
    {
        public string Email { get; set; }
        //senha hasheada
        public string Senha { get; set; }

        public string Nome { get; set; }
        public decimal Saldo { get; set; }
        public string Telefone {  get; set; }
        public List<Transacao> Transacoes { get; set; }

    }
}
