using SysCare.Application.Record.DTOs;
using SysCare.Domain.Exceptions;
using SysCare.Domain.Professional;
using SysCare.Domain.Record;
using MedicalRecordEntity = SysCare.Domain.Record.MedicalRecord;

namespace SysCare.Application.Record;

public sealed class RecordUseCase
{
    private readonly IMedicalRecordRepository _medicalRecordRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IProfessionalRepository _professionalRepository;

    public RecordUseCase(
        IMedicalRecordRepository medicalRecordRepository,
        IPatientRepository patientRepository,
        IProfessionalRepository professionalRepository)
    {
        _medicalRecordRepository = medicalRecordRepository;
        _patientRepository = patientRepository;
        _professionalRepository = professionalRepository;
    }

    public async Task<MedicalRecordDto> AddEntryAsync(Guid patientId, AddRecordEntryRequest request)
    {
        var patient = await _patientRepository.GetByIdAsync(patientId)
            ?? throw new NotFoundException("Paciente não encontrado.");

        var professional = await _professionalRepository.GetByIdAsync(request.ProfessionalId)
            ?? throw new NotFoundException("Profissional não encontrado.");

        var medicalRecord = await _medicalRecordRepository.GetByPatientIdAsync(patient.Id);

        var isNewRecord = medicalRecord is null;
        medicalRecord ??= MedicalRecordEntity.CreateFor(patient.Id);

        medicalRecord.AddEntry(request.Notes, professional.Id);

        if (isNewRecord)
            await _medicalRecordRepository.AddAsync(medicalRecord);
        else
            await _medicalRecordRepository.UpdateAsync(medicalRecord);

        return ToDto(medicalRecord);
    }

    public async Task<MedicalRecordDto> GetByPatientIdAsync(Guid patientId)
    {
        var medicalRecord = await _medicalRecordRepository.GetByPatientIdAsync(patientId)
            ?? throw new NotFoundException("Este paciente ainda não possui histórico de atendimento.");

        return ToDto(medicalRecord);
    }

    private static MedicalRecordDto ToDto(MedicalRecordEntity medicalRecord) => new(
        medicalRecord.Id,
        medicalRecord.PatientId,
        medicalRecord.Entries
            .Select(e => new RecordEntryDto(e.Id, e.Notes, e.AuthoredByProfessionalId, e.CreatedAt))
            .ToList());
}