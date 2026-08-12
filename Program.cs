using System.Numerics;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// Render/Fly/Railway kabi hostinglar PORT muhit o'zgaruvchisini beradi —
// ilova aynan o'sha portni tinglashi kerak.
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

// TASK #3 talabiga ko'ra: URL manzil emailingdan (harflar/raqamlardan boshqasi "_")
// hosil qilingan qism bilan tugashi kerak.
// Masalan email: bunyodmusaev007@email.com -> bunyodmusaev007_email_com
const string EmailPathSegment = "bunyodmusaev007_email_com";

app.MapGet($"/{EmailPathSegment}", (HttpContext ctx) =>
{
    string x = ctx.Request.Query["x"].ToString();
    string y = ctx.Request.Query["y"].ToString();

    if (!IsNaturalNumber(x) || !IsNaturalNumber(y))
        return Results.Text("NaN", "text/plain");

    var bx = BigInteger.Parse(x);
    var by = BigInteger.Parse(y);

    var result = Lcm(bx, by);
    return Results.Text(result.ToString(), "text/plain");
});

// Oddiy health-check — server tirikligini tekshirish uchun (masalan uni "uyg'otish")
app.MapGet("/", () => Results.Text("ok", "text/plain"));

app.Run();

static bool IsNaturalNumber(string s)
    => !string.IsNullOrEmpty(s) && Regex.IsMatch(s, "^[0-9]+$");

static BigInteger Lcm(BigInteger a, BigInteger b)
{
    if (a == 0 || b == 0) return 0;
    var gcd = BigInteger.GreatestCommonDivisor(a, b);
    return BigInteger.Abs(a / gcd * b);
}
