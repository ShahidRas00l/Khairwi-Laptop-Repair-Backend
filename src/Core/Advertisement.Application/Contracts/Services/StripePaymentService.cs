using Stripe;
using System.Linq;
using System.Threading.Tasks;

namespace Advertisement.Application.Contracts.Services;

public class StripePaymentService
{

    public StripePaymentService()
    {
        StripeConfiguration.ApiKey = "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";
    }

    public Token CreateToken(string cardNumber, int expMonth, int expYear, string cvc)
    {
        var tokenOptions = new TokenCreateOptions
        {
            Card = new TokenCardOptions
            {
                Number = cardNumber,
                ExpMonth = expMonth + "",
                ExpYear = expYear + "",
                Cvc = cvc
            }
        };

        var service = new TokenService();
        return service.Create(tokenOptions);
    }

    public async Task<Customer> CreateCustomer(string phone, string email, string sourceToken = null)
    {
        var service = new CustomerService();
        // Check if customer already exists
        var existingCustomer = await GetCustomerByEmail(email);
        if (existingCustomer != null)
        {
            var updateOptions = new CustomerUpdateOptions
            {
                Phone = phone,
                Source = sourceToken
            };
            existingCustomer = await service.UpdateAsync(existingCustomer.Id, updateOptions);
            return existingCustomer;
        }
        var options = new CustomerCreateOptions
        {
            Email = email,
            Phone = phone,
            Source = sourceToken
        };
        var customer = await service.CreateAsync(options);
        return customer;
    }

    public Charge CreateCharge(long amount, string currency, string customerId, string description = null)
    {
        var chargeOptions = new ChargeCreateOptions
        {
            Amount = amount,
            Currency = currency,
            Customer = customerId,
            Description = description,
        };

        var service = new ChargeService();
        return service.Create(chargeOptions);
    }
    public async Task<Charge> CreateCharge(int amount, string currency, string phone, string email, string sourceToken)
    {
        var customer = await CreateCustomer(phone, email, sourceToken);
        var options = new ChargeCreateOptions
        {
            Amount = amount,
            Currency = currency,
            Customer = customer.Id,
        };

        var service = new ChargeService();
        return await service.CreateAsync(options);
    }
    private async Task<Customer> GetCustomerByEmail(string email)
    {
        var service = new CustomerService();
        var options = new CustomerListOptions
        {
            Email = email,
            Limit = 1 // Limit the search to 1 result
        };

        var customers = await service.ListAsync(options);
        return customers.FirstOrDefault();
    }
    public string GetPaymentSecret(long? amount)
    {
        var options = new PaymentIntentCreateOptions
        {
            Amount = amount * 100, // Amount in cents (adjust this according to your requirements)
            Currency = "usd",
            // Other options like description, metadata, etc.
        };
        var service = new PaymentIntentService();

        var intent = service.Create(options);

        return intent.ClientSecret;
    }
}