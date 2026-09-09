using SysCare.Domain.Enums;
using SysCare.Domain.Exceptions;
using SysCare.Domain.Shared;
using SysCare.Domain.Shared.VO;
using SysCare.Domain.VO;

namespace SysCare.Domain.Auth;

public sealed class User : Entity, IAggregateRoot
{
  public Email Email { get; private set; } = null!;
  public string PasswordHash { get; private set; } = null!;
  public UserRole Role { get; private set; }
  public Guid? RelatedPatientId { get; private set; }
  public Guid? RelatedProfessionalId { get; private set; }
  public bool IsActive { get; private set; }

  // Construtor exclusivo para o EF Core materializar a entidade a partir do banco.
  // O EF preenche as propriedades (incluindo o owned type Email) via reflexão depois de instanciar.
  private User() { }

  private User(
    Guid id,
    Email email,
    string passwordHash,
    UserRole role,
    Guid? relatedPatientId,
    Guid? relatedProfessionalId) : base(id)
  {
    Email = email;
    PasswordHash = passwordHash;
    Role = role;
    RelatedPatientId = relatedPatientId;
    RelatedProfessionalId = relatedProfessionalId;
    IsActive = true;
  }

  public static User Create(
    string email,
    string passwordHash,
    UserRole role,
    Guid? relatedPatientId = null,
    Guid? relatedProfessionalId = null)
  {
    if (string.IsNullOrWhiteSpace(passwordHash))
      throw new DomainException("Hash de senha é obrigatório.");
    if (role == UserRole.Patient && relatedPatientId is null)
      throw new DomainException("Usuário com papel 'Patient' precisa estar vinculado a um paciente.");
    if (role == UserRole.Professional && relatedProfessionalId is null)
      throw new DomainException("Usuário com papel 'Professional' precisa estar vinculado a um profissional.");
    return new User(
      Guid.NewGuid(),
      Email.Create(email),
      passwordHash,
      role,
      relatedPatientId,
      relatedProfessionalId);
  }

  public void ChangePasswordHash(string newPasswordHash)
  {
    if (string.IsNullOrWhiteSpace(newPasswordHash))
      throw new DomainException("Hash de senha é obrigatório.");
    PasswordHash = newPasswordHash;
  }

  public void Deactivate() => IsActive = false;
  public void Activate() => IsActive = true;
}
