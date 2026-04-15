var builder = WebApplication.CreateBuilder(args);

// STUDENT COMMENT:
// The default template forgot this! 
// We HAVE to tell the builder to add support for Controllers, 
// otherwise it ignores our DinoController file completely.
builder.Services.AddControllers(); 

// These are for Swagger (the built-in API testing page)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// STUDENT COMMENT:
// This is the second magic line we needed. 
// It maps the URL routes (like /api/dino) to the actual code in our controller.
app.MapControllers(); 

app.Run();