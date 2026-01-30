using Microsoft.Extensions.DependencyInjection;
using TianJi.Application.Handlers;
using TianJi.Application.Services;
using TianJi.Domain.Services;

namespace TianJi.Infrastructure.Extensions;

/// <summary>
/// 依赖注入扩展
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTianJiServices(this IServiceCollection services)
    {
        // 注册领域服务
        services.AddScoped<IPackagingStrategy, PackagingService>();
        
        // 注册应用服务
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreateOrderCommandHandler>());
        
        return services;
    }
}