namespace ProvaPub.Services
{
    public class Servicos
    {
        WebApplicationBuilder _builder;
        public Servicos(WebApplicationBuilder builder) 
        { 
            _builder = builder;
        }

        public void RegistrarServicos() 
        { 
            _builder.Services.AddScoped<IProductService, ProductService>();
            _builder.Services.AddScoped<ICustomerService, CustomerService>();            
        }
    }
}
