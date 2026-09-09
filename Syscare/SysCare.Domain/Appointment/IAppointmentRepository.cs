


namespace SysCare.Domain.Appointment
{
    public interface IAppointmentRepository
    {
        Task<Appointment?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Appointment>> GetByPatientIdAsync(Guid patientId);
        Task<IReadOnlyList<Appointment>> GetByDateRangeAsync(DateTime start, DateTime end);
        Task AddAsync(Appointment appointment);
        Task UpdateAsync(Appointment appointment);
    }
}