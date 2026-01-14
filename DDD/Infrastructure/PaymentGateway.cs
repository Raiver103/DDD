namespace DDD.Infrastructure
{
    public interface IPaymentGateway
    {
        Task PayAsync(decimal amount);
    }

    public class FlakyPaymentGateway : IPaymentGateway
    {
        private readonly HttpClient _httpClient;

        public FlakyPaymentGateway(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task PayAsync(decimal amount)
        { 
            var random = new Random();
            if (random.Next(1, 10) > 5)
            {
                Console.WriteLine("The gateway is temporarily unavailable", null, System.Net.HttpStatusCode.InternalServerError);
            }
             
            await Task.Delay(100);

            Console.WriteLine($"Payment {amount} was successful!");
        }
    }
}
