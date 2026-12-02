using NextPatient.Models;

namespace NextPatient.Interfaces;

public interface IQueueRepository
{
    Task<Clinic?> GetClinicByIdAsync(int clinicId);
    Task<Doctor?> GetDoctorByIdAsync(int doctorId);
    Task<Patient?> GetPatientByIdAsync(int patientId);
    Task<Patient?> GetPatientByPhoneAsync(int clinicId, string phoneNumber);
    Task<Appointment?> GetAppointmentByIdAsync(int appointmentId);
    Task<QueueEntry?> GetQueueEntryByIdAsync(int queueEntryId);
    Task<QueueEntry?> GetByTrackingTokenAsync(string trackingToken);

    Task<List<QueueEntry>> GetDoctorQueueAsync(int doctorId, params QueueStatus[] statuses);
    Task<List<QueueEntry>> GetWaitingEntriesForDoctorAsync(int doctorId);

    Task<Patient> AddPatientAsync(Patient patient);
    Task<Appointment> AddAppointmentAsync(Appointment appointment);
    Task<QueueEntry> AddQueueEntryAsync(QueueEntry entry);
    Task UpdateAppointmentAsync(Appointment appointment);
    Task UpdateQueueEntryAsync(QueueEntry entry);
    Task<List<Appointment>> GetAppointmentsAsync(int clinicId, DateOnly? date = null, int? doctorId = null);
}