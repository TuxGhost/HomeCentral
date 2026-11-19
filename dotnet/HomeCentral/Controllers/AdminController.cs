using Home_Central.Data;
using Home_Central.Models;
using HomeCentral.Models;
using HomeCentral.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Controller;


namespace Home_Central.Controllers;

//[Authorize]
public class AdminController : Controller
{
    private readonly IConfiguration configuration;
    private readonly ApplicationDbContext context;    
    private readonly RoleViewModel roleViewModel = new RoleViewModel();
    public class DatabasesInfo {
        public string source { get; set; } = null!;
        public string destination { get; set; } = null!;
    }
    public AdminController(ApplicationDbContext context,IConfiguration configuration)
    {
        this.context = context;
        this.configuration = configuration;
    }
    public async Task<IActionResult> Databases()
    {
        List<DatabaseModel> databases = new List<DatabaseModel>();
        configuration.GetSection("Databases").Bind(databases);
        return View(databases);
    }
    [HttpPost]
    public async Task<IActionResult> DatabasesCopy([FromBody] DatabasesInfo di)
    {
        List<DatabaseModel> databases = new List<DatabaseModel>();
        string source = "";
        string destination = "";
        configuration.GetSection("Databases").Bind(databases);
        var dbService = new DatabaseServicecs();
        foreach(var db in databases)
        {
            if (db.Name == di.source) source = db.ConnectionString;
            if (db.Name == di.destination) destination = db.ConnectionString;
        }
        var result = await dbService.CopyFromMariaDb(source, destination);
        return Ok(result);        
        //return View(nameof(Databases), databases);
        //return Ok("Not copied");
    }
    [HttpPost]
    public async Task<IActionResult> DatabaseEnable(string Name,bool IsDefault,string ConnectionString)
    {
        List<DatabaseModel> databases = new List<DatabaseModel>();
        configuration.GetSection("Databases").Bind(databases);
        foreach(var db in databases)
        {
            if(Name == null)
            {
                if(db.ConnectionString == ConnectionString)
                {
                    db.IsDefault = true;                    
                }
            }
            else
            {
                if (db.Name == Name)
                {
                    db.IsDefault = true;
                }
            }
            
        }        
        return View(nameof(Databases), databases);
    }
    public async Task<IActionResult> Index()
    {
        var users = await context.Users.ToListAsync();        
        return View(users);
    }
    public async Task<IActionResult> Users()
    {
        var users = await context.Users.ToListAsync();
        return View(users);
    }
    public async Task <IActionResult> Roles()
    {
        roleViewModel.Roles = await context.Roles.ToListAsync();
        return View(roleViewModel);
    }
    public async Task <IActionResult> System()
    {
        return View();
    }
    public async Task<IActionResult> UserRoles()
    {
        var userroles = await context.UserRoles.ToListAsync();
        return View(userroles);
    }
    public IActionResult Details()
    {
        return View();
    }
    public  async Task<IActionResult> UserDetail(string Id)
    {
        IdentityUserModel user = new IdentityUserModel();
        user.User = await context.Users.FindAsync(Id)
            ?? throw new InvalidOperationException("User not found");
        if(context!= null)
        {
            if (user.User != null)
            {
                user.Roles = await context!.UserRoles
                    .Where(ur => ur.UserId == Id)
                    .Join(context.Roles, ur => ur.RoleId!, r => r.Id!, (ur, r) => r.Name!)
                    .ToListAsync();

            }
            user.AvailableRoles = await context.Roles.ToListAsync();
        }
        
        return View(user);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddUserRole(string userid, string selectedRoleId)
    {
        var nw = new IdentityUserRole<string> {
            RoleId = selectedRoleId,
            UserId = userid
        };
        context.UserRoles.Add(nw);
        _ = await context.SaveChangesAsync();

        return View(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> RemoveUserRole(string userid, string rolename)
    {
        var dbRole = await context.Roles.Where(r => r.Name == rolename).FirstOrDefaultAsync();
        var nw = new IdentityUserRole<string>
        {
            RoleId = dbRole!.Id.ToString(),
            UserId = userid
        };
        context.UserRoles.Remove(nw);
        _ = await context.SaveChangesAsync();

        return View(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> AddRole(RoleViewModel viewModel)
    {        
        if(ModelState.IsValid)
        {
            await context.Roles.AddAsync(new IdentityRole
            {
                Name = viewModel.RoleName,
                NormalizedName = viewModel.RoleName.ToUpper()
            });
            _ = await context.SaveChangesAsync();
            
        }
        roleViewModel.Roles = await context.Roles.ToListAsync();
        return View(nameof(Roles), roleViewModel);
    }
    [HttpPost]
    public async Task<IActionResult> RemoveRole(string id)
    {
        string[] keys = { id };
        IdentityRole? ir = await context.Roles.FindAsync(keys);
        if(ir != null)
        {
            context.Roles.Remove(ir);
            await context.SaveChangesAsync();
        }
        roleViewModel.Roles = await context.Roles.ToListAsync();
        return View(nameof(Roles), roleViewModel);        
    }
}
