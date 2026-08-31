var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string Css = """
    body {
      font-family: "Segoe UI", Arial, sans-serif;
      background: #F2F3F1;
      color: #1B2422;
      display: flex;
      align-items: center;
      justify-content: center;
      min-height: 100vh;
      margin: 0;
    }
    .card {
      background: #FFFFFF;
      border: 1px solid #DADFDC;
      border-radius: 14px;
      padding: 32px 36px;
      box-shadow: 0 8px 24px -12px rgba(20,30,27,.15);
      text-align: center;
      max-width: 360px;
    }
    h1 { font-size: 22px; margin: 0 0 18px; }
    input {
      font-size: 16px;
      padding: 9px 12px;
      border: 1px solid #DADFDC;
      border-radius: 8px;
      width: 100%;
      box-sizing: border-box;
      margin-bottom: 12px;
    }
    button {
      background: #0E6B57;
      color: #fff;
      border: none;
      border-radius: 8px;
      padding: 10px 20px;
      font-size: 15px;
      font-weight: 700;
      cursor: pointer;
      width: 100%;
    }
    p { font-size: 17px; }
    a { color: #0E6B57; text-decoration: none; font-weight: 600; }
    """;

string Page(string body) => $"""
    <!DOCTYPE html>
    <html lang="he" dir="rtl">
    <head>
      <meta charset="utf-8">
      <title>שלום קלוד</title>
      <style>
    {Css}
      </style>
    </head>
    <body>
      <div class="card">{body}</div>
    </body>
    </html>
    """;

app.MapGet("/", () => Results.Content(Page("""
    <h1>שלום! מה השם שלך?</h1>
    <form action="/greet" method="get">
      <input name="name" placeholder="הקלד את השם שלך" required>
      <button type="submit">שלח</button>
    </form>
    """), "text/html; charset=utf-8"));

app.MapGet("/greet", (string name) => Results.Content(Page($"""
    <p>נעים להכיר, <b>{name}</b>!<br>זו התוכנית הכי פשוטה שבנינו ביחד — הפעם עם חלון אמיתי.</p>
    <p><a href="/">חזרה</a></p>
    """), "text/html; charset=utf-8"));

app.Run();
