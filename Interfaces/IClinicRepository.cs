using NextPatient.Models;

namespace NextPatient.Interfaces;

public interface IClinicRepository
{
    Task<List<Clinic>> GetAllClinicsAsync();
    Task<Clinic?> GetClinicByIdAsync(int clinicId);
    Task<Clinic> AddClinicAsync(Clinic clinic);

    Task<List<Doctor>> GetDoctorsByClinicAsync(int clinicId);
    Task<Doctor> AddDoctorAsync(Doctor doctor);
    Task<Clinic?> GetByLoginEmailAsync(string loginEmail);
}