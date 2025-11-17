using Microsoft.Extensions.DependencyInjection;
using MiniSimulator.BusinessLogic.Matches;
using MiniSimulator.BusinessLogic.MatchSimulation;

namespace MiniSimulator.BusinessLogic
{
    /// <summary>
    /// This class is an easy way to add all MiniSimulator Business Logic services to a DI container.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddMiniSimulatorServices(this IServiceCollection services)
        {
            services.AddTransient<ISimulator, Simulator>();
            services.AddTransient<IMatchupGenerator, BasicMatchupGenerator>();
            services.AddTransient<IMatchResultGenerator, MatchResultGenerator>();
            services.AddTransient<IMatchResultProcessor, MatchResultProcessor>();
            services.AddSimulations();

            return services;
        }

        private static IServiceCollection AddSimulations(this IServiceCollection services)
        {
            services.AddTransient<ISimulation, FoulSimulation>();
            services.AddTransient<ISimulation, ScoringSimulation>();

            return services;
        }
    }
}
