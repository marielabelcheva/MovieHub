namespace MovieHub.Web.Extensions
{
    public static class MovieHubPolicyCollection
    {
        public static IServiceCollection AddApplicationPolicies(this IServiceCollection services)
        {
            services.AddAuthorizationBuilder()
                .AddPolicy("GuestOrClientOnly", policy => policy.RequireAssertion(context =>
                {
                    var user = context.User;
                    return !user.IsInRole("Administrator");
                }));

            return services;
        }
    }
}
