var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// app.MapGet("/", () => "Hello World!");

//It Accepts the request irrespective of the HTTP methods.
//To Specifically work for POST, PUT any other methods, include as MapGet(), MapPost()
app.Map("welcome", async (context) =>
{
    await context.Response.WriteAsync("Welcome to ASP.NET Core! The Routing Begins");
});


//Working around with the MapGet(), kept it for the default part of the code
app.MapGet("/", async (context) =>
{
    await context.Response.WriteAsync("Call from the MapGet!");
});

//working with the MapPost()
app.MapPost("/post", async (context) =>
{
    await context.Response.WriteAsync("Post from the MapPost!");
});



app.Run();
