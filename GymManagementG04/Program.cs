using GymManagementG04.DbContexts;
using GymManagementG04.Entitys.Identitys;
using GymManagementG04.Profiles;
using GymManagementG04.Repositorys.Classes;
using GymManagementG04.Repositorys.Interface;
using GymManagementG04.Services.Classes;
using GymManagementG04.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GymManagementG04
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IplanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberShipRepository,MemberShipRepository>();
            builder.Services.AddScoped<IMemberRepository,MemberRepository>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ISessionRepositorycs, SessionRepository>();
           


            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberServic, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAnalyticaService, AnalyticaService>();


            builder.Services.AddScoped(typeof( IGenericRepository<>) , typeof( GenericRepository<>) );

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>
                ( config => 
                { config.User.RequireUniqueEmail = true;
                    config.Password.RequiredLength = 6;
                    config.Lockout.MaxFailedAccessAttempts = 5;
                    config.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);

                } ).AddEntityFrameworkStores<GymDbContext>().AddDefaultTokenProviders();



            builder.Services.AddAutoMapper(options =>
            {
                options.AddProfile(new MappingProfile());
            });

            builder.Services.AddDbContext<GymDbContext>
                (options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));





            var app = builder.Build();

             await app.MagrationSeedData();



            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
