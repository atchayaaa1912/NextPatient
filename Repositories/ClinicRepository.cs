using Microsoft.EntityFrameworkCore;
using NextPatient.Data;
using NextPatient.Interfaces;
using NextPatient.Models;

namespace NextPatient.Repositories;

public class ClinicRepository : IClinicRepository
{
    private readonly ApplicationDbContext _context;

    public ClinicRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Clinic>> GetAllClinicsAsync()
    {
        return await _context.Clinics
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Clinic?> GetClinicByIdAsync(int clinicId)
    {
        return await _context.Clinics
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == clinicId);
    }

    public async Task<Clinic> AddClinicAsync(Clinic clinic)
    {
        await _context.Clinics.AddAsync(clinic);
        await _context.SaveChangesAsync();
        return clinic;
    }

    public async Task<List<Doctor>> GetDoctorsByClinicAsync(int clinicId)
    {
        return await _context.Doctors
            .AsNoTracking()
            .Where(d => d.ClinicId == clinicId)
            .ToListAsync();
    }

    public async Task<Doctor> AddDoctorAsync(Doctor doctor)
    {
        await _context.Doctors.AddAsync(doctor);
        await _context.SaveChangesAsync();
        return doctor;
    }

    public async Task<Clinic?> GetByLoginEmailAsync(string loginEmail)
    {
        var normalized = loginEmail.Trim().ToLowerInvariant();
        return await _context.Clinics
            .FirstOrDefaultAsync(c => c.LoginEmail.ToLower() == normalized);
    }

    
}