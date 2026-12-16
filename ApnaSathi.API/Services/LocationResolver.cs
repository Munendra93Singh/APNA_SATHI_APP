using ApnaSathi.Domain;
using ApnaSathi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ApnaSathi.API.Services;

internal static class LocationResolver
{
    public static async Task<Village> ResolveAsync(ApnaSathiDbContext db, string villageName, string districtName, string stateName)
    {
        var state = await db.States.FirstOrDefaultAsync(x => x.Name == stateName);
        if (state is null)
        {
            state = new State { Name = stateName };
            db.States.Add(state);
            await db.SaveChangesAsync();
        }

        var district = await db.Districts.FirstOrDefaultAsync(x => x.Name == districtName && x.StateId == state.Id);
        if (district is null)
        {
            district = new District { Name = districtName, StateId = state.Id };
            db.Districts.Add(district);
            await db.SaveChangesAsync();
        }

        var village = await db.Villages.FirstOrDefaultAsync(x => x.Name == villageName && x.DistrictId == district.Id);
        if (village is null)
        {
            village = new Village { Name = villageName, DistrictId = district.Id };
            db.Villages.Add(village);
            await db.SaveChangesAsync();
        }

        return village;
    }
}
