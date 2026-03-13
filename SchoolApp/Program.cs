using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SchoolApp.Configuration;
using SchoolApp.Data;
using SchoolApp.Helpers;
using SchoolApp.Repositories;
using SchoolApp.Services;
using Serilog;

namespace SchoolApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        // edw eprepe na exv eviromental db pass klp 
        builder.Services.AddDbContext<SchoolAppDbContext>(options => options.UseSqlServer(connectionString));
        builder.Services.AddRepositories();
        builder.Services.AddScoped<IApplicationService, ApplicationService>();
        builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MapperConfig>());
        builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));
        
        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
            {
                var jwtSettings = builder.Configuration.GetSection("Authentication");
                options.IncludeErrorDetails = true;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = "https://localhost:5001/",
                    ValidateAudience = true,
                    ValidAudience = "https://localhost:5001/",
                    
                    ValidateLifetime = true,  //  διαβεβαιώνει ότι δεν εχει γινει expired.
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!))
                };
            }
            );

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AngularClient", b => b.WithOrigins("https://localhost:4200")
                .AllowAnyMethod()
                .AllowAnyHeader()
            );

        });
        
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("LocalClient", b => b.WithOrigins("https://localhost:5001")
                .AllowAnyMethod()
                .AllowAnyHeader()
            );

        });
        
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", b => b.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader()
            );

        });

        // builder.Services.AddControllers().AddJsonOptions(options =>
        // {
        //     options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        //     options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        // });
        
        builder.Services.AddControllers().AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
            options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Serialize;
            options.SerializerSettings.Converters.Add(new StringEnumConverter());
        });
        
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo{ Title = "SchoolApp", Version = "v1" });
            options.SupportNonNullableReferenceTypes(); // default true > .NET 6
            options.OperationFilter<AuthorizeOperationFilter>();
            options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme,
                new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme.",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    BearerFormat = "JWT"
                });
            
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SchoolApp v1"));
        }

        app.UseHttpsRedirection();
        app.UseCors("AllowAll");
        app.UseAuthentication();
        
        app.UseAuthorization();

        app.UseMiddleware<ErrorHandlerMiddleware>();
        app.MapControllers();

        app.Run();
    }
}