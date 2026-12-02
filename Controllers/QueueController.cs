using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextPatient.DTOs;
using NextPatient.Interfaces;
using NextPatient.Models;

namespace NextPatient.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QueueController : ControllerBase
{
    private readonly IQueueRepository _queueRepository;

    public QueueController(IQueueRepository queueRepository)
    {
        _queueRepository = queueRepository;
    }

    // GET: api/queue/doctor/{doctorId}
    [HttpGet("doctor/{doctorId:int}")]
    public async Task<ActionResult<IEnumerable<QueueItemResponse>>> GetDoctorQueue(int doctorId)
    {
        if (!TryGetAuthenticatedClinicId(out int clinicId))
            return Unauthorized("Invalid clinic token.");

        var doctor = await _queueRepository.GetDoctorByIdAsync(doctorId);
        if (doctor is null)
            return NotFound("Doctor not found.");

        if (doctor.ClinicId != clinicId)
            return Forbid();

        int avgMinutes = GetConsultationMinutes(doctor);
        var entries = await _queueRepository.GetDoctorQueueAsync(
            doctorId,
            QueueStatus.Waiting,
            QueueStatus.InConsultation,
            QueueStatus.Hold
        );

        var waitingEntries = entries
            .Where(e => e.Status == QueueStatus.Waiting)
            .ToList();

        var response = entries.Select(entry =>
        {
            int position = entry.Status == QueueStatus.Waiting
                ? waitingEntries.FindIndex(w => w.Id == entry.Id) + 1
                : 0;

            int estimatedWait = entry.Status == QueueStatus.Waiting
                ? Math.Max(position - 1, 0) * avgMinutes
                : 0;

            return MapToQueueItemResponse(entry, position, estimatedWait);
        }).ToList();

        return Ok(response);
    }

    // GET: api/queue/track/{trackingToken}
    [HttpGet("track/{trackingToken}")]
    [AllowAnonymous]
    public async Task<ActionResult<PatientTrackingResponse>> TrackByToken(string trackingToken)
    {
        var entry = await _queueRepository.GetByTrackingTokenAsync(trackingToken);
        if (entry is null)
            return NotFound("Invalid or expired tracking token.");

        int avgMinutes = GetConsultationMinutes(entry.Doctor);
        var waitingEntries = await _queueRepository.GetWaitingEntriesForDoctorAsync(entry.DoctorId);

        int positionAhead = entry.Status == QueueStatus.Waiting
            ? waitingEntries.FindIndex(w => w.Id == entry.Id)
            : 0;

        int positionInQueue = entry.Status == QueueStatus.Waiting
            ? positionAhead + 1
            : 0;

        int estimatedWait = entry.Status == QueueStatus.Waiting
            ? Math.Max(positionAhead, 0) * avgMinutes
            : 0;

        return Ok(new PatientTrackingResponse
        {
            TrackingToken = entry.TrackingToken,
            ClinicName = entry.Doctor.Clinic.Name,
            DoctorName = entry.Doctor.FullName,
            RoomNumber = entry.Doctor.RoomNumber,
            PatientName = entry.Patient.FullName,
            Status = entry.Status,
            PositionInQueue = positionInQueue,
            EstimatedWaitMinutes = estimatedWait
        });
    }

    // POST: api/queue/walk-in
    [HttpPost("walk-in")]
    public async Task<ActionResult<QueueItemResponse>> CheckInWalkIn([FromBody] CheckInWalkInRequest request)
    {
        if (!TryGetAuthenticatedClinicId(out int clinicId))
            return Unauthorized("Invalid clinic token.");

        if (request.ClinicId > 0 && request.ClinicId != clinicId)
            return Forbid();

        var clinic = await _queueRepository.GetClinicByIdAsync(clinicId);
        if (clinic is null)
            return BadRequest("Clinic not found.");

        var doctor = await _queueRepository.GetDoctorByIdAsync(request.DoctorId);
        if (doctor is null || doctor.ClinicId != clinicId)
            return BadRequest("Invalid DoctorId for the authenticated clinic.");

        Patient? patient = null;

        if (request.PatientId.HasValue)
        {
            patient = await _queueRepository.GetPatientByIdAsync(request.PatientId.Value);
            if (patient is null)
                return BadRequest("Patient not found.");

            if (patient.ClinicId != clinicId)
                return Forbid();
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.PatientFullName) ||
                string.IsNullOrWhiteSpace(request.PatientPhoneNumber))
            {
                return BadRequest("Provide PatientId, or provide PatientFullName and PatientPhoneNumber.");
            }

            patient = await _queueRepository.GetPatientByPhoneAsync(
                clinicId,
                request.PatientPhoneNumber.Trim()
            );

            if (patient is null)
            {
                patient = await _queueRepository.AddPatientAsync(new Patient
                {
                    ClinicId = clinicId,
                    FullName = request.PatientFullName.Trim(),
                    PhoneNumber = request.PatientPhoneNumber.Trim(),
                    Email = string.IsNullOrWhiteSpace(request.PatientEmail) ? null : request.PatientEmail.Trim(),
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        var entry = new QueueEntry
        {
            ClinicId = clinicId,
            DoctorId = request.DoctorId,
            PatientId = patient.Id,
            TrackingToken = Guid.NewGuid().ToString("N"),
            QueueType = request.QueueType == QueueType.Emergency ? QueueType.Emergency : QueueType.WalkIn,
            Status = QueueStatus.Waiting,
            PriorityRank = request.PriorityRank,
            CheckedInAt = DateTime.UtcNow
        };

        var saved = await _queueRepository.AddQueueEntryAsync(entry);
        saved.Patient = patient;
        saved.Doctor = doctor;

        var waitingEntries = await _queueRepository.GetWaitingEntriesForDoctorAsync(request.DoctorId);
        int position = waitingEntries.FindIndex(w => w.Id == saved.Id) + 1;
        int estimatedWait = Math.Max(position - 1, 0) * GetConsultationMinutes(doctor);

        return CreatedAtAction(
            nameof(TrackByToken),
            new { trackingToken = saved.TrackingToken },
            MapToQueueItemResponse(saved, position, estimatedWait)
        );
    }

    // POST: api/queue/appointments
    [HttpPost("appointments")]
    public async Task<ActionResult<AppointmentResponse>> CreateAppointment([FromBody] CreateAppointmentRequest request)
    {
        if (!TryGetAuthenticatedClinicId(out int clinicId))
            return Unauthorized("Invalid clinic token.");

        if (request.ClinicId > 0 && request.ClinicId != clinicId)
            return Forbid();

        var clinic = await _queueRepository.GetClinicByIdAsync(clinicId);
        if (clinic is null)
            return BadRequest("Clinic not found.");

        var doctor = await _queueRepository.GetDoctorByIdAsync(request.DoctorId);
        if (doctor is null || doctor.ClinicId != clinicId)
            return BadRequest("Invalid DoctorId for the authenticated clinic.");

        var patient = await _queueRepository.GetPatientByIdAsync(request.PatientId);
        if (patient is null)
            return BadRequest("Invalid PatientId.");

        if (patient.ClinicId != clinicId)
            return Forbid();

        var appointment = new Appointment
        {
            ClinicId = clinicId,
            DoctorId = request.DoctorId,
            PatientId = request.PatientId,
            ScheduledDate = request.ScheduledDate,
            SlotTime = request.SlotTime,
            WindowStart = request.WindowStart,
            WindowEnd = request.WindowEnd,
            Reason = request.Reason,
            Status = AppointmentStatus.Booked
        };

        var created = await _queueRepository.AddAppointmentAsync(appointment);

        return Ok(new AppointmentResponse
        {
            Id = created.Id,
            ClinicId = created.ClinicId,
            DoctorId = created.DoctorId,
            DoctorName = doctor.FullName,
            PatientId = created.PatientId,
            PatientName = patient.FullName,
            ScheduledDate = created.ScheduledDate,
            SlotTime = created.SlotTime,
            WindowStart = created.WindowStart,
            WindowEnd = created.WindowEnd,
            Reason = created.Reason,
            Status = created.Status
        });
    }

    // POST: api/queue/check-in-appointment
    [HttpPost("check-in-appointment")]
    public async Task<ActionResult<QueueItemResponse>> CheckInAppointment([FromBody] CheckInAppointmentRequest request)
    {
        if (!TryGetAuthenticatedClinicId(out int clinicId))
            return Unauthorized("Invalid clinic token.");

        var appointment = await _queueRepository.GetAppointmentByIdAsync(request.AppointmentId);
        if (appointment is null)
            return NotFound("Appointment not found.");

        if (appointment.ClinicId != clinicId)
            return Forbid();

        if (appointment.QueueEntry is not null)
            return Conflict("Appointment is already checked into the queue.");

        var doctor = await _queueRepository.GetDoctorByIdAsync(appointment.DoctorId);
        if (doctor is null || doctor.ClinicId != clinicId)
            return BadRequest("Doctor not found for the authenticated clinic.");

        appointment.Status = AppointmentStatus.CheckedIn;
        await _queueRepository.UpdateAppointmentAsync(appointment);

        var entry = new QueueEntry
        {
            ClinicId = clinicId,
            DoctorId = appointment.DoctorId,
            PatientId = appointment.PatientId,
            AppointmentId = appointment.Id,
            TrackingToken = Guid.NewGuid().ToString("N"),
            QueueType = QueueType.Appointment,
            Status = QueueStatus.Waiting,
            PriorityRank = request.PriorityRank,
            CheckedInAt = DateTime.UtcNow
        };

        var saved = await _queueRepository.AddQueueEntryAsync(entry);
        saved.Patient = appointment.Patient;
        saved.Doctor = doctor;

        var waitingEntries = await _queueRepository.GetWaitingEntriesForDoctorAsync(appointment.DoctorId);
        int position = waitingEntries.FindIndex(w => w.Id == saved.Id) + 1;
        int estimatedWait = Math.Max(position - 1, 0) * GetConsultationMinutes(doctor);

        return CreatedAtAction(
            nameof(TrackByToken),
            new { trackingToken = saved.TrackingToken },
            MapToQueueItemResponse(saved, position, estimatedWait)
        );
    }

    // PATCH: api/queue/{queueEntryId}/status
    [HttpPatch("{queueEntryId:int}/status")]
    public async Task<ActionResult<QueueItemResponse>> UpdateStatus(
        int queueEntryId,
        [FromBody] UpdateQueueStatusRequest request)
    {
        if (!TryGetAuthenticatedClinicId(out int clinicId))
            return Unauthorized("Invalid clinic token.");

        var entry = await _queueRepository.GetQueueEntryByIdAsync(queueEntryId);
        if (entry is null)
            return NotFound("Queue entry not found.");

        if (entry.ClinicId != clinicId)
            return Forbid();

        entry.Status = request.Status;

        if (request.PriorityRank.HasValue)
            entry.PriorityRank = request.PriorityRank.Value;

        if (request.Status == QueueStatus.InConsultation && entry.StartedAt is null)
            entry.StartedAt = DateTime.UtcNow;

        if (request.Status == QueueStatus.Done && entry.CompletedAt is null)
            entry.CompletedAt = DateTime.UtcNow;

        await _queueRepository.UpdateQueueEntryAsync(entry);

        var waitingEntries = await _queueRepository.GetWaitingEntriesForDoctorAsync(entry.DoctorId);
        int position = entry.Status == QueueStatus.Waiting
            ? waitingEntries.FindIndex(w => w.Id == entry.Id) + 1
            : 0;

        int estimatedWait = entry.Status == QueueStatus.Waiting
            ? Math.Max(position - 1, 0) * GetConsultationMinutes(entry.Doctor)
            : 0;

        return Ok(MapToQueueItemResponse(entry, position, estimatedWait));
    }

    // GET: api/queue/appointments?date=2026-12-03&doctorId=1
    [HttpGet("appointments")]
    public async Task<ActionResult<IEnumerable<AppointmentResponse>>> GetAppointments(
        [FromQuery] DateOnly? date = null,
        [FromQuery] int? doctorId = null)
    {
        if (!TryGetAuthenticatedClinicId(out int clinicId))
            return Unauthorized("Invalid clinic token.");

        var appointments = await _queueRepository.GetAppointmentsAsync(clinicId, date, doctorId);

        var response = appointments.Select(a => new AppointmentResponse
        {
            Id = a.Id,
            ClinicId = a.ClinicId,
            DoctorId = a.DoctorId,
            DoctorName = a.Doctor?.FullName ?? string.Empty,
            PatientId = a.PatientId,
            PatientName = a.Patient?.FullName ?? string.Empty,
            ScheduledDate = a.ScheduledDate,
            SlotTime = a.SlotTime,
            WindowStart = a.WindowStart,
            WindowEnd = a.WindowEnd,
            Reason = a.Reason,
            Status = a.Status
        }).ToList();

        return Ok(response);
    }

    private bool TryGetAuthenticatedClinicId(out int clinicId)
    {
        clinicId = 0;
        var claimValue = User.FindFirstValue("clinicId")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(claimValue, out clinicId) && clinicId > 0;
    }

    private static int GetConsultationMinutes(Doctor doctor)
    {
        if (doctor.AverageConsultationMinutes > 0)
            return doctor.AverageConsultationMinutes;

        return doctor.Clinic?.DefaultConsultationMinutes > 0
            ? doctor.Clinic.DefaultConsultationMinutes
            : 15;
    }

    private static QueueItemResponse MapToQueueItemResponse(
        QueueEntry entry,
        int position,
        int estimatedWaitMinutes)
    {
        return new QueueItemResponse
        {
            QueueEntryId = entry.Id,
            TrackingToken = entry.TrackingToken,
            Position = position,
            EstimatedWaitMinutes = estimatedWaitMinutes,
            PatientId = entry.PatientId,
            PatientName = entry.Patient?.FullName ?? string.Empty,
            PatientPhoneNumber = entry.Patient?.PhoneNumber ?? string.Empty,
            AppointmentId = entry.AppointmentId,
            QueueType = entry.QueueType,
            Status = entry.Status,
            PriorityRank = entry.PriorityRank,
            CheckedInAt = entry.CheckedInAt,
            StartedAt = entry.StartedAt
        };
    }
}