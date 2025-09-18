
namespace EmpAttendance.Domain.DTO.Worker
{
    public record WorkerResponseDto(
        int Id,
        string Name,
        string Position,
        string Department,
        DateTime EmploymentDate
    );
    public record WorkerCreateDto(
        string Name,
        string? Address,
        int PositionId,
        int DepartmentId,
        DateTime EmploymentDate);

    public record WorkerUpdateDto(
        int Id,
        string Name,
        string? Address,
        int PositionId,
        DateTime EmploymentDate);

    public record WorkerResponseDtoID(
    int Id,
    string Name,
    string? Address,
    int PositionId,
    string PositionTitle,
    int DepartmentId,
    string DepartmentTitle,
    DateTime EmploymentDate
);
}