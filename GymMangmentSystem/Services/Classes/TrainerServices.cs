using GymManagementSystemGroup03;
using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem.Services;


public interface ITrainerService
{
    Task<List<TrainerViewModel>> GetAllAsync();
    Task<TrainerDetailsViewModel?> GetDetailsAsync(int id);
    Task<EditTrainerViewModel?> GetForEditAsync(int id);
    Task<string?> CreateAsync(CreateTrainerViewModel model);
    Task<string?> UpdateAsync(int id, EditTrainerViewModel model);
    Task<string?> DeleteAsync(int id);
}

public class TrainerService : ITrainerService
{
    private readonly GymDbContext _context;

    public TrainerService(GymDbContext context) => _context = context;

    public async Task<List<TrainerViewModel>> GetAllAsync()
    {
        var trainers = await _context.Trainers.AsNoTracking().ToListAsync();

        return trainers.Select(t => new TrainerViewModel
        {
            Id = t.Id,
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Specialization = t.Specialization.ToString(),
            Address = FormatAddress(t.address)
        }).ToList();
    }

    public async Task<TrainerDetailsViewModel?> GetDetailsAsync(int id)
    {
        var t = await _context.Trainers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return null;

        return new TrainerDetailsViewModel
        {
            Id = t.Id,
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Specialization = t.Specialization.ToString(),
            Address = FormatAddress(t.address),
            Gender = t.Gender?.ToString() ?? "-",
            DateOfBirth = t.DateOfBirth,
            HireDate = t.HireDate
        };
    }

    public async Task<EditTrainerViewModel?> GetForEditAsync(int id)
    {
        var t = await _context.Trainers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return null;

        return new EditTrainerViewModel
        {
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Specialties = t.Specialization,
            BuildingNumber = t.address.BuildingNumber,
            Street = t.address.Street,
            City = t.address.City
        };
    }

    public async Task<string?> CreateAsync(CreateTrainerViewModel model)
    {
        var dateOfBirth = model.DateOfBirth!.Value.Date;

        if (dateOfBirth > DateTime.Today.AddYears(-16))
            return "The trainer must be at least 16 years old.";

        if (await _context.Trainers.AnyAsync(t => t.Email == model.Email))
            return "Email is already used.";

        if (await _context.Trainers.AnyAsync(t => t.Phone == model.Phone))
            return "Phone is already used.";

        _context.Trainers.Add(new Trainer
        {
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            DateOfBirth = dateOfBirth,
            Gender = model.Gender,
            Specialization = model.Specialties!.Value,
            HireDate = DateTime.Now,
            address = new Address
            {
                BuildingNumber = model.BuildingNumber!.Value,
                Street = model.Street,
                City = model.City
            }
        });

        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> UpdateAsync(int id, EditTrainerViewModel model)
    {
        var trainer = await _context.Trainers.FirstOrDefaultAsync(t => t.Id == id);
        if (trainer is null) return "Trainer not found.";

        if (await _context.Trainers.AnyAsync(t => t.Id != id && t.Email == model.Email))
            return "Email is already used.";

        if (await _context.Trainers.AnyAsync(t => t.Id != id && t.Phone == model.Phone))
            return "Phone is already used.";

        trainer.Email = model.Email;
        trainer.Phone = model.Phone;
        trainer.Specialization = model.Specialties!.Value;
        trainer.address.BuildingNumber = model.BuildingNumber!.Value;
        trainer.address.Street = model.Street;
        trainer.address.City = model.City;
        trainer.UpdateAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> DeleteAsync(int id)
    {
        var trainer = await _context.Trainers.FirstOrDefaultAsync(t => t.Id == id);
        if (trainer is null) return "Trainer not found.";

        if (await _context.Sessions.AnyAsync(s => s.TrainerId == id))
            return "A trainer with sessions can't be deleted.";

        _context.Trainers.Remove(trainer);
        await _context.SaveChangesAsync();
        return null;
    }

    private static string FormatAddress(Address a) =>
        $"{a.BuildingNumber} {a.Street}, {a.City}";
}