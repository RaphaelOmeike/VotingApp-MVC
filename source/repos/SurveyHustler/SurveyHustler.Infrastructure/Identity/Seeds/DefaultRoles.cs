using Microsoft.AspNetCore.Identity;
using SurveyHustler.Application.Enums;
using SurveyHustler.Domain.Entities;

namespace SurveyHustler.Infrastructure.Identity.Seeds
{
    public static class DefaultRoles
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            //Seed Roles
            await roleManager.CreateAsync(new IdentityRole(Roles.SuperAdmin.ToString()));
            await roleManager.CreateAsync(new IdentityRole(Roles.Admin.ToString()));
            await roleManager.CreateAsync(new IdentityRole(Roles.Creator.ToString()));
            await roleManager.CreateAsync(new IdentityRole(Roles.Respondent.ToString()));
        }
    }
}
