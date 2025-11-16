using recruit_dotnetframework.Abstractions;
using recruit_dotnetframework.Filters;
using recruit_dotnetframework.Repository.Card;
using recruit_dotnetframework.Services;
using SimpleInjector;
using SimpleInjector.Integration.WebApi;
using System.Web.Http;

namespace recruit_dotnetframework.App_Start
{
    public static class DependencyConfig
    {
        public static void Register(HttpConfiguration config)
        {
            var container = new Container();

            container.Register<ICardService, CardService>(Lifestyle.Singleton);
            container.Register<ICardRepository, InMemoryCardRepository>(Lifestyle.Singleton);
            container.Register<CardProcessingExceptionFilter>(Lifestyle.Singleton);

            container.RegisterWebApiControllers(config);
            container.Verify();

            config.DependencyResolver = new SimpleInjectorWebApiDependencyResolver(container);
        }
    }
}