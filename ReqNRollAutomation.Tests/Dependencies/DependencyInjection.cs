using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Reqnroll.Microsoft.Extensions.DependencyInjection;
using ReqNRollAutomation.Framework.Configuration;

namespace ReqNRollAutomation.Tests.Dependencies
{
    
    public static class DependencyInjection
    {
        [ScenarioDependencies]
        public static IServiceCollection CreateServices()
        {
            return ServiceRegistration.RegisterServices();
        }


    }
}