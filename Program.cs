using Microsoft.Extensions.DependencyInjection;
using ConsoleApp1.Repository;
using ConsoleApp1.Repository.Impl;
using ConsoleApp1.Services;
using ConsoleApp1.Services.Impl;
using ConsoleApp1.View;

var services = new ServiceCollection();

services.AddSingleton<IEtudiantRepository, EtudiantRepository>();
services.AddSingleton<INoteRepository, NoteRepository>();

services.AddSingleton<IEtudiantService, EtudiantService>();
services.AddSingleton<INoteService, NoteService>();

services.AddTransient<ConsoleView>();

var provider = services.BuildServiceProvider();

var view = provider.GetService<ConsoleView>();
if (view != null)
{
    view.Run();
}
else
{
    Console.WriteLine("Erreur lors de la création de la vue.");
}
