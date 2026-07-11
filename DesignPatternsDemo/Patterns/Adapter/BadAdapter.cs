namespace DesignPatternsDemo.Patterns.Adapter
{
    // Third-party library with incompatible interface
    public class XmlPaymentGateway
    {
        public string ProcessPaymentXml(string xmlRequest)
        {
            return $"<response><status>OK</status><message>Payment of {xmlRequest} processed</message></response>";
        }
    }

    // Our system expects this interface
    public interface IPaymentProcessor
    {
        bool ProcessPayment(decimal amount, string currency);
        string GetStatus();
    }

    // BAD: Client code must know about both interfaces and convert manually
    public class BadPaymentClient
    {
        private readonly XmlPaymentGateway _gateway;

        public BadPaymentClient(XmlPaymentGateway gateway)
        {
            _gateway = gateway;
        }

        public void Pay(decimal amount, string currency)
        {
            // Client is responsible for conversion - violates SRP
            var xml = $"<request><amount>{amount}</amount><currency>{currency}</currency></request>";
            var response = _gateway.ProcessPaymentXml(xml);
            Console.WriteLine($"[BadClient] Raw XML response: {response}");
        }
    }
}
