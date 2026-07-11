namespace DesignPatternsDemo.Patterns.Adapter
{
    public class PaymentAdapter : IPaymentProcessor
    {
        private readonly XmlPaymentGateway _gateway;
        private string _lastResponse = string.Empty;

        public PaymentAdapter(XmlPaymentGateway gateway)
        {
            _gateway = gateway;
        }

        public bool ProcessPayment(decimal amount, string currency)
        {
            var xml = $"<request><amount>{amount}</amount><currency>{currency}</currency></request>";
            _lastResponse = _gateway.ProcessPaymentXml(xml);
            return _lastResponse.Contains("<status>OK</status>");
        }

        public string GetStatus()
        {
            return _lastResponse;
        }
    }

    public class GoodPaymentClient
    {
        private readonly IPaymentProcessor _processor;

        public GoodPaymentClient(IPaymentProcessor processor)
        {
            _processor = processor;
        }

        public void Pay(decimal amount, string currency)
        {
            var success = _processor.ProcessPayment(amount, currency);
            Console.WriteLine($"[GoodClient] Payment {(success ? "succeeded" : "failed")}");
            Console.WriteLine($"[GoodClient] Status: {_processor.GetStatus()}");
        }
    }
}
