using Microsoft.EntityFrameworkCore;
using NextPatient.Data;
using NextPatient.Interfaces;
using NextPatient.Models;

namespace NextPatient.Repositories;

public class QueueRepository : IQueueRepository
{
    private readonly ApplicationDbContext _context;

    public QueueRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Clinic?> GetClinicByIdAsync(int clinicId)
    {
        return await _context.Clinics
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == clinicId);
    }

    public async Task<Doctor?> GetDoctorByIdAsync(int doctorId)
    {
        return await _context.Doctors
            .Include(d => d.Clinic)
            .FirstOrDefaultAsync(d => d.Id == doctorId);
    }

    public async Task<Patient?> GetPatientByIdAsync(int patientId)
    {
        return await _context.Patients
            .FirstOrDefaultAsync(p => p.Id == patientId);
    }

    public async Task<Patient?> GetPatientByPhoneAsync(int clinicId, string phoneNumber)
    {
        return await _context.Patients
            .FirstOrDefaultAsync(p => p.ClinicId == clinicId && p.PhoneNumber == phoneNumber);
    }

    public async Task<Appointment?> GetAppointmentByIdAsync(int appointmentId)
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.QueueEntry)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);
    }

    public async Task<QueueEntry?> GetQueueEntryByIdAsync(int queueEntryId)
    {
        return await _context.QueueEntries
            .Include(q => q.Patient)
            .Include(q => q.Doctor)
                .ThenInclude(d => d.Clinic)
            .FirstOrDefaultAsync(q => q.Id == queueEntryId);
    }

    public async Task<QueueEntry?> GetByTrackingTokenAsync(string trackingToken)
    {
        return await _context.QueueEntries
            .AsNoTracking()
            .Include(q => q.Patient)
            .Include(q => q.Doctor)
                .ThenInclude(d => d.Clinic)
            .FirstOrDefaultAsync(q => q.TrackingToken == trackingToken);
    }

    public async Task<List<QueueEntry>> GetDoctorQueueAsync(int doctorId, params QueueStatus[] statuses)
    {
        var query = _context.QueueEntries
            .AsNoTracking()
            .Include(q => q.Patient)
            .Where(q => q.DoctorId == doctorId);

        if (statuses.Length > 0)
        {
            query = query.Where(q => statuses.Contains(q.Status));
        }

        return await query
            .OrderByDescending(q => q.QueueType == QueueType.Emergency)
            .ThenByDescending(q => q.PriorityRank)
            .ThenBy(q => q.CheckedInAt)
            .ThenBy(q => q.Id)
            .ToListAsync();
    }

    public async Task<List<QueueEntry>> GetWaitingEntriesForDoctorAsync(int doctorId)
    {
        return await GetDoctorQueueAsync(doctorId, QueueStatus.Waiting);
    }

    public async Task<Patient> AddPatientAsync(Patient patient)
    {
        await _context.Patients.AddAsync(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<Appointment> AddAppointmentAsync(Appointment appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    public async Task<QueueEntry> AddQueueEntryAsync(QueueEntry entry)
    {
        await _context.QueueEntries.AddAsync(entry);
        await _context.SaveChangesAsync();
        return entry;
    }

    public async Task UpdateAppointmentAsync(Appointment appointment)
    {
        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateQueueEntryAsync(QueueEntry entry)
    {
        _context.QueueEntries.Update(entry);
        await _context.SaveChangesAsync();
    }

   
    public async Task<List<Appointment>> GetAppointmentsAsync(int clinicId, DateOnly? date = null, int? doctorId = null)
    {
        var query = _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.ClinicId == clinicId);

        if (date.HasValue)
        {
            query = query.Where(a => a.ScheduledDate == date.Value);
        }

        if (doctorId.HasValue)
        {
            query = query.Where(a => a.DoctorId == doctorId.Value);
        }

        return await query
            .OrderBy(a => a.ScheduledDate)
            .ThenBy(a => a.SlotTime)
            .ThenBy(a => a.Id)
            .ToListAsync();
    }
}