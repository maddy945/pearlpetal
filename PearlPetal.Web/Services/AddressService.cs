using PearlPetal.Web.Data;
using PearlPetal.Web.Models;
using PearlPetal.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Web.Services;

public interface IAddressService
{
    Task<List<AddressViewModel>> GetAddressesAsync(string userId);
    Task<AddressViewModel?> GetAddressAsync(string userId, int addressId);
    Task<bool> SaveAsync(string userId, AddressViewModel model);
    Task<bool> DeleteAsync(string userId, int addressId);
    Task<bool> SetDefaultAsync(string userId, int addressId);
}

public class AddressService : IAddressService
{
    private readonly AppDbContext _db;

    public AddressService(AppDbContext db) => _db = db;

    public async Task<List<AddressViewModel>> GetAddressesAsync(string userId)
    {
        return await _db.Addresses
            .AsNoTracking()
            .Where(a => a.ApplicationUserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => a.Label)
            .Select(a => ToViewModel(a))
            .ToListAsync();
    }

    public async Task<AddressViewModel?> GetAddressAsync(string userId, int addressId)
    {
        var address = await _db.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == addressId && a.ApplicationUserId == userId);

        return address is null ? null : ToViewModel(address);
    }

    public async Task<bool> SaveAsync(string userId, AddressViewModel model)
    {
        Address entity;
        var isNew = model.Id == 0;

        if (isNew)
        {
            entity = new Address { ApplicationUserId = userId };
        }
        else
        {
            var existing = await _db.Addresses
                .FirstOrDefaultAsync(a => a.Id == model.Id && a.ApplicationUserId == userId);

            if (existing is null)
            {
                return false;
            }
            entity = existing;
        }

        entity.Label = model.Label.Trim();
        entity.FullName = model.FullName.Trim();
        entity.Line1 = model.Line1.Trim();
        entity.Line2 = string.IsNullOrWhiteSpace(model.Line2) ? null : model.Line2.Trim();
        entity.City = model.City.Trim();
        entity.PostalCode = model.PostalCode.Trim();
        entity.Country = model.Country.Trim();

        var others = await _db.Addresses
            .Where(a => a.ApplicationUserId == userId && a.Id != entity.Id)
            .ToListAsync();

        var makeDefault = model.IsDefault || !others.Any(a => a.IsDefault);
        if (makeDefault)
        {
            foreach (var other in others)
            {
                other.IsDefault = false;
            }
        }
        entity.IsDefault = makeDefault;

        if (isNew)
        {
            _db.Addresses.Add(entity);
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(string userId, int addressId)
    {
        var address = await _db.Addresses
            .FirstOrDefaultAsync(a => a.Id == addressId && a.ApplicationUserId == userId);

        if (address is null)
        {
            return false;
        }

        _db.Addresses.Remove(address);

        if (address.IsDefault)
        {
            var next = await _db.Addresses
                .Where(a => a.ApplicationUserId == userId && a.Id != addressId)
                .OrderBy(a => a.Id)
                .FirstOrDefaultAsync();

            if (next is not null)
            {
                next.IsDefault = true;
            }
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetDefaultAsync(string userId, int addressId)
    {
        var addresses = await _db.Addresses
            .Where(a => a.ApplicationUserId == userId)
            .ToListAsync();

        if (!addresses.Any(a => a.Id == addressId))
        {
            return false;
        }

        foreach (var address in addresses)
        {
            address.IsDefault = address.Id == addressId;
        }

        await _db.SaveChangesAsync();
        return true;
    }

    private static AddressViewModel ToViewModel(Address a) => new()
    {
        Id = a.Id,
        Label = a.Label,
        FullName = a.FullName,
        Line1 = a.Line1,
        Line2 = a.Line2,
        City = a.City,
        PostalCode = a.PostalCode,
        Country = a.Country,
        IsDefault = a.IsDefault
    };
}
