using DesignPatternsDemo.Patterns.Adapter;
using Xunit;

namespace DesignPatternsDemo.Tests.Adapter;

public class AdapterTests
{
    [Fact]
    public void PaymentAdapter_ProcessPayment_ReturnsTrue()
    {
        var gateway = new XmlPaymentGateway();
        var adapter = new PaymentAdapter(gateway);

        var result = adapter.ProcessPayment(100m, "USD");

        Assert.True(result);
    }

    [Fact]
    public void PaymentAdapter_GetStatus_ContainsOK()
    {
        var gateway = new XmlPaymentGateway();
        var adapter = new PaymentAdapter(gateway);

        adapter.ProcessPayment(50m, "EUR");

        Assert.Contains("<status>OK</status>", adapter.GetStatus());
    }

    [Fact]
    public void PaymentAdapter_CorrectlyFormatsXml()
    {
        var gateway = new XmlPaymentGateway();
        var adapter = new PaymentAdapter(gateway);

        adapter.ProcessPayment(99.99m, "IRR");

        var status = adapter.GetStatus();
        Assert.Contains("99.99", status);
        Assert.Contains("IRR", status);
    }

    [Fact]
    public void GoodPaymentClient_DoesNotThrow()
    {
        var gateway = new XmlPaymentGateway();
        var adapter = new PaymentAdapter(gateway);
        var client = new GoodPaymentClient(adapter);

        var exception = Record.Exception(() => client.Pay(100m, "USD"));

        Assert.Null(exception);
    }

    [Fact]
    public void PaymentAdapter_ImplementsIPaymentProcessor()
    {
        var gateway = new XmlPaymentGateway();
        var adapter = new PaymentAdapter(gateway);

        Assert.IsAssignableFrom<IPaymentProcessor>(adapter);
    }

    [Fact]
    public void BadPaymentClient_DoesNotThrow()
    {
        var gateway = new XmlPaymentGateway();
        var client = new BadPaymentClient(gateway);

        var exception = Record.Exception(() => client.Pay(100m, "USD"));

        Assert.Null(exception);
    }
}
