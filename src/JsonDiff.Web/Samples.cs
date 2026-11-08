namespace JsonDiff.Web;

/// <summary>Example documents offered on the studio page so the diff is easy to try.</summary>
public sealed record Sample(string Id, string Label, string Left, string Right);

public static class Samples
{
    public static IReadOnlyList<Sample> All { get; } = new[]
    {
        new Sample(
            "config",
            "Service config",
            """
            {
              "service": "checkout",
              "replicas": 2,
              "timeoutMs": 3000,
              "features": {
                "coupons": true,
                "giftCards": false
              },
              "regions": ["us-east", "us-west"],
              "owner": "payments"
            }
            """,
            """
            {
              "service": "checkout",
              "replicas": 4,
              "timeoutMs": 3000,
              "features": {
                "coupons": true,
                "giftCards": true,
                "applePay": true
              },
              "regions": ["us-east", "eu-west"]
            }
            """),
        new Sample(
            "user",
            "User record",
            """
            {
              "id": 7,
              "name": "Ada Lovelace",
              "active": true,
              "roles": ["admin", "editor"],
              "profile": { "city": "London", "age": 36 }
            }
            """,
            """
            {
              "id": 7,
              "name": "Ada King",
              "active": true,
              "roles": ["editor", "admin"],
              "profile": { "city": "London", "age": 37, "title": "Countess" }
            }
            """),
        new Sample(
            "order",
            "Order payload",
            """
            {
              "orderId": "A-1001",
              "total": 42.5,
              "currency": "USD",
              "items": [
                { "sku": "pen", "qty": 2 },
                { "sku": "pad", "qty": 1 }
              ],
              "paid": false
            }
            """,
            """
            {
              "orderId": "A-1001",
              "total": 42.50,
              "currency": "EUR",
              "items": [
                { "sku": "pen", "qty": 3 },
                { "sku": "pad", "qty": 1 },
                { "sku": "ink", "qty": 1 }
              ],
              "paid": true
            }
            """),
    };
}
