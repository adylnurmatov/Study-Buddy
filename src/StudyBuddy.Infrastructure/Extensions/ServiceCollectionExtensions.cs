using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Application.Services;
using StudyBuddy.Infrastructure.AI;
using StudyBuddy.Infrastructure.Data;
using StudyBuddy.Infrastructure.Repositories;

namespace StudyBuddy.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddDatabase(configuration)
            .AddRepositories()
            .AddAI(configuration)
            .AddApplicationServices();

        return services;
    }

    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
    {
        var connStr = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

        services.AddDbContext<StudyBuddyDbContext>(opt =>
        {
            opt.UseNpgsql(connStr, npg =>
            {
                npg.MigrationsAssembly(typeof(StudyBuddyDbContext).Assembly.FullName);
                npg.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorCodesToAdd: null);
                npg.CommandTimeout(60);
            });
        });

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ILectureRepository, LectureRepository>();
        services.AddScoped<ISummaryRepository, SummaryRepository>();
        services.AddScoped<IQuizRepository, QuizRepository>();
        services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }

    private static IServiceCollection AddAI(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<OpenAISettings>(config.GetSection(OpenAISettings.SectionName));

        var settings = config.GetSection(OpenAISettings.SectionName).Get<OpenAISettings>()
            ?? throw new InvalidOperationException("OpenAI configuration section is missing.");

        if (string.IsNullOrWhiteSpace(settings.ApiKey))
            throw new InvalidOperationException("OpenAI:ApiKey is not configured.");

        var kernelBuilder = Kernel.CreateBuilder();
        kernelBuilder.AddOpenAIChatCompletion(modelId: settings.ModelId, apiKey: settings.ApiKey);
        var kernel = kernelBuilder.Build();

        services.AddSingleton(kernel);
        services.AddSingleton<IChatCompletionService>(_ => kernel.GetRequiredService<IChatCompletionService>());
        services.AddScoped<IAIService, SemanticKernelAIService>();

        return services;
    }

    private static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ILectureService, LectureService>();
        services.AddScoped<ISummaryService, SummaryService>();
        services.AddScoped<IQuizService, QuizService>();
        services.AddScoped<IChatService, ChatService>();
        return services;
    }
}
