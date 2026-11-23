

using Microsoft.Extensions.DependencyInjection;
using Refit;
using ThiDuaKhenThuong.Shared.Clients;

namespace ThiDuaKhenThuong.Shared.Extensions
{
    public static class SharedServiceCollectionExtensions
    {
        public static IServiceCollection AddQuanTriApiClient(this IServiceCollection services, string baseUrl)
        {
            services.AddRefitClient<IQuanTriApi>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl));

            return services;
        }
        public static IServiceCollection AddKhenThuongApiClient(this IServiceCollection services, string baseUrl)
        {
            services.AddRefitClient<IKhenThuongApi>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl));

            return services;
        }
        public static IServiceCollection AddPhongTraoApiClient(this IServiceCollection services, string baseUrl)
        {
            services.AddRefitClient<IPhongTraoApi>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl));

            return services;
        }
    }
}
