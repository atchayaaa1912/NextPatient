using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NextPatient.DTOs;
using NextPatient.Interfaces;
using NextPatient.Models;
using NextPatient.Repositories;
using NextPatient.Services;

namespace NextPatient.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClinicsController : ControllerBase
{
    private readonly IClinicRepository _clinicRepository;
    private readonly IPasswordHasher<Clinic> _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public ClinicsController(
        IClinicRepository clinicRepository,
        IPasswordHasher<Clinic> passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _clinicRepository = clinicRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    private bool TryGetAuthenticatedClinicId(out int clinicId)
    {
        clinicId = 0;
        var claimValue = User.FindFirst("clinicId")?.Value;
        return int.TryParse(claimValue, out clinicId) && clinicId > 0;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ClinicAuthResponse>> Register([FromBody] RegisterClinicRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.LoginEmail) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Clinic name, login email, and password are required.");
        }

        var existing = await _clinicRepository.GetByLoginEmailAsync(request.LoginEmail);
        if (existing is not null)
        {
            return Conflict("A clinic with this login email already exists.");
        }

        var clinic = new Clinic
        {
            Name = request.Name.Trim(),
            LoginEmail = request.LoginEmail.Trim().ToLowerInvariant(),
            Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            DefaultConsultationMinutes = 15
        };

        clinic.PasswordHash = _passwordHasher.HashPassword(clinic, request.Password);

        var created = await _clinicRepository.AddClinicAsync(clinic);
        var token = _jwtTokenService.GenerateToken(created);

        return Ok(new ClinicAuthResponse
        {
            Clinic = MapToClinicResponse(created),
            Token = token
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<ClinicAuthResponse>> Login([FromBody] LoginClinicRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.LoginEmail) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Login email and password are required.");
        }

        var clinic = await _clinicRepository.GetByLoginEmailAsync(request.LoginEmail);
        if (clinic is null)
        {
            return Unauthorized("Invalid login email or password.");
        }

        var result = _passwordHasher.VerifyHashedPassword(clinic, clinic.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized("Invalid login email or password.");
        }

        var token = _jwtTokenService.GenerateToken(clinic);

        return Ok(new ClinicAuthResponse
        {
            Clinic = MapToClinicResponse(clinic),
            Token = token
        });
    }

    // GET: api/clinics/me
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ClinicResponse>> GetCurrentClinic()
    {
        if (!TryGetAuthenticatedClinicId(out var clinicId))
            return Unauthorized("Missing or invalid clinic token.");


        var clinic = await _clinicRepository.GetClinicByIdAsync(clinicId);
        if (clinic is null)
            return NotFound("Clinic not found.");

        return Ok(MapToClinicResponse(clinic));
    }

    // GET: api/clinics/doctors
    [Authorize]
    [HttpGet("doctors")]
    public async Task<ActionResult<IEnumerable<DoctorResponse>>> GetMyClinicDoctors()
    {
        if (!TryGetAuthenticatedClinicId(out var clinicId))
            return Unauthorized("Missing or invalid clinic token.");

        var clinic = await _clinicRepository.GetClinicByIdAsync(clinicId);
        if (clinic is null)
            return NotFound("Clinic not found.");

        var doctors = await _clinicRepository.GetDoctorsByClinicAsync(clinicId);
        return Ok(doctors.Select(MapToDoctorResponse));
    }

    // POST: api/clinics/doctors
    [Authorize]
    [HttpPost("doctors")]
    public async Task<ActionResult<DoctorResponse>> AddDoctorToMyClinic([FromBody] CreateDoctorRequest request)
    {
        if (!TryGetAuthenticatedClinicId(out var clinicId))
            return Unauthorized("Missing or invalid clinic token.");

        var clinic = await _clinicRepository.GetClinicByIdAsync(clinicId);
        if (clinic is null)
            return NotFound("Clinic not found.");

        if (string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest("Doctor full name is required.");

        var doctor = new Doctor
        {
            ClinicId = clinicId,
            FullName = request.FullName.Trim(),
            Specialization = string.IsNullOrWhiteSpace(request.Specialization) ? null : request.Specialization.Trim(),
            RoomNumber = request.RoomNumber.Trim(),
            AverageConsultationMinutes = request.AverageConsultationMinutes
        };

        var created = await _clinicRepository.AddDoctorAsync(doctor);
        return Ok(MapToDoctorResponse(created));
    }

   

    private static ClinicResponse MapToClinicResponse(Clinic clinic) => new()
    {
        Id = clinic.Id,
        Name = clinic.Name,
        Address = clinic.Address,
        Phone = clinic.Phone,
        OpeningTime = clinic.OpeningTime,
        ClosingTime = clinic.ClosingTime,
        DefaultConsultationMinutes = clinic.DefaultConsultationMinutes
    };

    private static DoctorResponse MapToDoctorResponse(Doctor doctor) => new()
    {
        Id = doctor.Id,
        ClinicId = doctor.ClinicId,
        FullName = doctor.FullName,
        Specialization = doctor.Specialization,
        RoomNumber = doctor.RoomNumber,
        AverageConsultationMinutes = doctor.AverageConsultationMinutes,
        IsAvailable = doctor.IsAvailable
    };
}