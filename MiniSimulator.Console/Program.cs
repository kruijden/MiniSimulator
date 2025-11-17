using Microsoft.Extensions.DependencyInjection;
using MiniSimulator.BusinessLogic;
using MiniSimulator.BusinessLogic.Teams;
using MiniSimulator.Console.UIModels;
using MiniSimulator.Storage;

/// <summary>
/// I did not have time to try and implement a fancy front end so in true back end fashion I've kept the interface as a console application.
/// It sets up dependency injection, gets user input for the number of tournaments to simulate, and displays the results in the console.
/// </summary>

var serviceCollection = new ServiceCollection();
ConfigureServices(serviceCollection);
var serviceProvider = serviceCollection.BuildServiceProvider();

var simulator = serviceProvider.GetRequiredService<ISimulator>();

GetUserInput(simulator);

static void ConfigureServices(IServiceCollection services)
{
    services.AddMiniSimulatorServices();
    services.AddSingleton<ITeamRepository, MemoryTeamRepository>();
}

static void PlayRound(ISimulator simulator)
{
    var results = simulator.PlayRound();
    Console.WriteLine();
    Console.WriteLine($"Round played:");

    foreach (var result in results)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(result.ToString());
        Console.ForegroundColor = ConsoleColor.White;
    }
}

static void PlayTournament(ISimulator simulator)
{
    try
    {
        var rounds = simulator.InitializeSimulation();
        Console.WriteLine("Simulation initialized");

        for (int i = 0; i < rounds; i++)
        {
            PlayRound(simulator);
        }

        var teamStates = simulator.GetCurrentTeamStates();
        var UIGameState = new GameState(teamStates);
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(UIGameState.ToString());
        Console.ForegroundColor = ConsoleColor.White;
    }
    catch (Exception ex)
    {
        switch (ex)
        {
            case SimulationException:
                Console.WriteLine("There was a problem simulating the matches, please tell whoever programmed this to be better.");
                break;
            default:
                Console.WriteLine("An unexpected error occurred during the simulation.");
                break;
        }
        return;
    }
}

static void GetUserInput(ISimulator simulator)
{
    Console.WriteLine("Please enter the number of tournaments you want to simulate:");
    var userInput = Console.ReadLine();
    if (int.TryParse(userInput, out var numberOfTournaments))
    {
        for (int i = 0; i < numberOfTournaments; i++)
        {
            Console.WriteLine($"Starting tournament {i + 1}");
            PlayTournament(simulator);
            Console.WriteLine($"Finished tournament {i + 1}");
        }
        Console.WriteLine("Finished simulation, do you want to try again? (y/n)");
        var retryInput = Console.ReadLine();
        if (retryInput != null && retryInput.ToLower() == "y")
        {
            GetUserInput(simulator);
        }
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a valid number.");
        GetUserInput(simulator);
    }
}