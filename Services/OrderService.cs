using ProvaPub.Models;
using ProvaPub.Repository;

namespace ProvaPub.Services
{
	public class OrderService
	{
        TestDbContext _ctx;		

        public OrderService(TestDbContext ctx)
        {
            _ctx = ctx;            
        }

        public async Task<Order> PayOrder(string paymentMethod, decimal paymentValue, int customerId)
		{
            Pagamentos pagamentos = null;

            if (paymentMethod == "pix")
			{
				pagamentos = new Pagamentos(new PagamentoPix());
            }
			else if (paymentMethod == "creditcard")
			{
				pagamentos = new Pagamentos(new PagamentoCredCard());
            }
			else if (paymentMethod == "paypal")
			{
				pagamentos = new Pagamentos(new PagamentoPayPal());
            }          

            pagamentos.Executar(paymentValue); // Processa o pagamento

            return await InsertOrder(new Order() //Retorna o pedido para o controller
            {				
                Value = paymentValue
            });

		}

		public async Task<Order> InsertOrder(Order order)
        {
			//Insere pedido no banco de dados
			order.OrderDate = DateTime.UtcNow; // Define a data do pedido como UTC

            return (await _ctx.Orders.AddAsync(order)).Entity;
        }

    }
}
