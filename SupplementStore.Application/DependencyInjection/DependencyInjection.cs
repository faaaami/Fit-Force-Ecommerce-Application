using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Application.Services;
using System.Reflection;

namespace SupplementStore.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();


        services.AddValidatorsFromAssembly(
    Assembly.GetExecutingAssembly());
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<INotificationService, NotificationService>();

        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }
}