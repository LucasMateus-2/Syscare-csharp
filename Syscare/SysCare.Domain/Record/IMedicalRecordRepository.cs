namespace SysCare.Domain.Record;

public interface IMedicalRecordRepository
{
    Task<MedicalRecord?> GetByPatientIdAsync(Guid patientId);
    Task AddAsync(MedicalRecord medicalRecord);
    Task UpdateAsync(MedicalRecord medicalRecord);
}