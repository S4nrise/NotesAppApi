using NotesAppApi.Abstract;
using NotesAppApi.NoteRepository;
using NotesAppApi.Route;
using NotesAppApi.Services;
using NotesAppApi.Storage;
using NotesAppApi.Voult;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
builder.Services.AddSingleton<UserStorage>();
builder.Services.AddSingleton<NotesStorage>();
builder.Services.AddSingleton(sp => sp.GetRequiredService<UserStorage>().users);//Gemini протолкнул для фикса счетчика
builder.Services.AddSingleton(sp => sp.GetRequiredService<NotesStorage>().notes);//Сам плохо понял че это, но по сути объяснение для DI че к чему относится для счетчика
builder.Services.AddSingleton(typeof(ICounterIdService<>), typeof(CounterIdService<>));

builder.Services.AddSingleton<INoteRepository,NoteRepository>();
builder.Services.AddSingleton<IUserRepository, UserRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.EndpointsUsers();
app.EndpointsNotes();

app.UseStatusCodePages();
app.Run();