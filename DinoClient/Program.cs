var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// We have to register the HttpClient here. 
// We are hardcoding the localhost URL for now so we can test it on our machine.
// When we move to Docker, we'll change this to read from an environment variable!
// We read the API URL from the environment variables. 
// If it's missing (like when running outside Docker), it defaults back to localhost so it doesn't crash!
var apiUrl = builder.Configuration["ApiSettings:BaseAddress"] ?? "http://localhost:5177";

builder.Services.AddHttpClient("DinoAPI", client =>
{
    client.BaseAddress = new Uri(apiUrl); 
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
