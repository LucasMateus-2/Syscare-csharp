// Application/Patient/PatientUseCase.cs

using SysCare.Application.Patient.DTOs;
using SysCare.Domain.Exceptions;
using SysCare.Domain.Patient;
using PatientEntity = SysCare.Domain.Patient.Patient;

namespace SysCare.Application.Patient;

public sealed class PatientUseCase
{
    private readonly IPatientRepository _patientRepository;

    public PatientUseCase(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public async Task<PatientDto> RegisterAsync(RegisterPatientRequest request)
    {
        var existing = await _patientRepository.GetByCpfAsync(request.Cpf);
        if (existing is not null)
            throw new ConflictException("Já existe um paciente cadastrado com este CPF.");

        var patient = PatientEntity.Create(
            request.Name,
            request.Cpf,
            request.DateOfBirth,
            request.Email,
            request.PhoneNumber);

        await _patientRepository.AddAsync(patient);

        return ToDto(patient);
    }

    public async Task<PatientDto> GetByIdAsync(Guid id)
    {
        var patient = await _patientRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Paciente não encontrado.");

        return ToDto(patient);
    }

    public async Task<IReadOnlyList<PatientDto>> GetAllAsync()
    {
        var patients = await _patientRepository.GetAllAsync();
        return patients.Select(ToDto).ToList();
    }

    public async Task DeactivateAsync(Guid id)
    {
        var patient = await _patientRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Paciente não encontrado.");

        patient.Deactivate();
        await _patientRepository.UpdateAsync(patient);
    }

    private static PatientDto ToDto(PatientEntity patient) => new(
        patient.Id,
        patient.Name,
        patient.Cpf.Value,
        patient.DateOfBirth,
        patient.Email.Value,
        patient.PhoneNumber.Value,
        patient.IsActive);
}