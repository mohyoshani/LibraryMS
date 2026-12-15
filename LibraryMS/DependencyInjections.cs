namespace LibraryMS
{
    public static class DependencyInjections
    {
        public static void InjectAll(this IServiceCollection services)
        {
            services.AddScoped<IRepository<Author>, Repository<Author>>();
            services.AddScoped<IRepository<Publisher>, Repository<Publisher>>();
            services.AddScoped<IRepository<Category>, Repository<Category>>();
            services.AddScoped<IRepository<Book>, Repository<Book>>();
            services.AddTransient<IFileHandler, FileHandler>();
        }
    }
}
