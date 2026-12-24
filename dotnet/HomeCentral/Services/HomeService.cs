using Home_Central.Data;
using Home_Central.Data.Entities;
using HomeCentral.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Immutable;

namespace Home_Central.Services;

public class HomeService : IHomeService
{
    private readonly HomeDbContext context;
    private readonly ILogger<HomeService> logger;
    private IEnumerable<Linken>? linken;
    public HomeService(HomeDbContext context,ILogger<HomeService> logger) 
    {
        this.context = context;
        this.logger = logger;
    }

    public async Task DeleteHomeText(HomeText text)
    {
        context.Remove(text);
        await context.SaveChangesAsync();   
    }

    public async Task<HomeText?> GetHomeTextAsync(int Id)
    {
        try
        {
            var result = await context.HomeTexts.FindAsync(Id);
            return result;
        } catch(Exception ex)
        {
            logger.LogError(ex, "Error retrieving HomeText with Id {Id}", Id);
            throw;
        }

    }

    public async Task<IEnumerable<HomeText>> GetHomeTextsAsync()
    {
            var result = await context.HomeTexts.ToListAsync();
            return result;
    }
    public async Task<IEnumerable<Linken>> GetLinken()
    {
        if(linken != null)
            linken = await context.Linken.ToListAsync();
        return linken??new List<Linken>();
    }

    public async Task PostHomeText(HomeText text)
    {        
        context.HomeTexts.Add(text);
        await context.SaveChangesAsync();
    }

    public async Task UpdateHomeText(HomeText text)
    {
        context.Update(text);
        await context.SaveChangesAsync();
    }
}
