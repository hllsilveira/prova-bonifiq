namespace ProvaPub.Services
{
    public interface IPagamentos
    {
        void ProcessarPagamento(decimal valor);
    }

    public class Pagamentos
    {
        private readonly IPagamentos _pagamento;

        public Pagamentos(IPagamentos pagamento)
        {
            _pagamento = pagamento;
        }

        public void Executar(decimal valor)
        {
            _pagamento.ProcessarPagamento(valor);
        }
    }


    public class PagamentoPix : IPagamentos
    {
        public void ProcessarPagamento(decimal valor)
        {
            // pagamento via Pix
        }
    }

    public class PagamentoCredCard : IPagamentos
    {
        public void ProcessarPagamento(decimal valor)
        {
            // pagamento via CredCard
        }
    }

    public class PagamentoPayPal : IPagamentos
    {
        public void ProcessarPagamento(decimal valor)
        {
            // pagamento via PayPal
        }
    }
}
