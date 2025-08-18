namespace ProvaPub.Models
{
	public class Order
	{
		public int Id { get; set; }
		public decimal Value { get; set; }
		public int CustomerId { get; set; }
		private DateTime orderDate; 
		
		public Customer Customer { get; set; }



        public DateTime OrderDate { 
			get => DataBrasilia(orderDate); 
			set => orderDate = DateTime.UtcNow; 
		}

        private DateTime DataBrasilia(DateTime Data)
        {
            // Convertendo de UTC para UTC-3 (Horário de Brasília)
            TimeZoneInfo zonaBrasil = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
            DateTime dataBrasil = TimeZoneInfo.ConvertTimeFromUtc(Data, zonaBrasil);

            return dataBrasil;
        }
    }
}
