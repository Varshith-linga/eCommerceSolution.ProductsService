using DataAccessLayer.Context;
using DataAccessLayer.Repositories;
using DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer;
public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services,IConfiguration config)
    {
        services.AddDbContext<AppplicationDbContext>(options => {
            options.UseMySQL(config.GetConnectionString("DefaultConnection")!);
        });
        services.AddScoped<IProductRepository,ProductRepository>();
        return services;
    }
}
