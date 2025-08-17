using AssignmentOne.Config;

var builder = WebApplication.CreateBuilder(args);

var serviceRegistration = new ServiceRegistration();
serviceRegistration.OnLoad(builder.Services, builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();