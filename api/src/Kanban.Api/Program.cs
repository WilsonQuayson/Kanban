using Kanban.Infrastructure.Data;
using Kanban.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Kanban.Application.Interfaces.Repositories;
using Kanban.Application.Interfaces.Services;
using Kanban.Application.Services;
using Kanban.Infrastructure.Repositories;

namespace Kanban.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers and OpenAPI
            builder.Services.AddControllers();

            builder.Services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Components ??= new OpenApiComponents();

                    document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        Description = "Enter your Identity access token."
                    };

                    document.SecurityRequirements.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        }] = Array.Empty<string>()
                    });

                    return Task.CompletedTask;
                });
            });

            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.User.RequireUniqueEmail = true;
            });

            //DI
            builder.Services.AddScoped<IBoardRepository, BoardRepository>();
            builder.Services.AddScoped<IBoardService, BoardService>();

            builder.Services.AddScoped<IBoardColumnRepository, BoardColumnRepository>();
            builder.Services.AddScoped<IBoardColumnService, BoardColumnService>();

            builder.Services.AddScoped<IKanbanTaskRepository, KanbanTaskRepository>();
            builder.Services.AddScoped<IKanbanTaskService, KanbanTaskService>();

            builder.Services.AddScoped<IBoardMemberRepository, BoardMemberRepository>();
            builder.Services.AddScoped<IBoardMemberService, BoardMemberService>();

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Identity
            builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
                .AddEntityFrameworkStores<AppDbContext>();

            builder.Services.AddAuthorization();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Kanban API v1"));
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapGroup("/api/auth").MapIdentityApi<ApplicationUser>();

            app.Run();
        }
    }
}