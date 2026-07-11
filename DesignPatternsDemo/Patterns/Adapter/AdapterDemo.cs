namespace DesignPatternsDemo.Patterns.Adapter
{
    public static class AdapterDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Adapter Pattern ===\n");

            var gateway = new XmlPaymentGateway();

            Console.WriteLine("--- Bad Adapter (Client Handles Conversion) ---");
            var badClient = new BadPaymentClient(gateway);
            badClient.Pay(99.99m, "USD");
            Console.WriteLine("Client code is coupled to XML format.\n");

            Console.WriteLine("--- Good Adapter (Clean Interface) ---");
            var adapter = new PaymentAdapter(gateway);
            var goodClient = new GoodPaymentClient(adapter);
            goodClient.Pay(99.99m, "USD");
            Console.WriteLine("Client only knows IPaymentProcessor - XML details are hidden.\n");

            Console.WriteLine("Adapter lets incompatible interfaces work together.\n");
        }
    }
}
