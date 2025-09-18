namespace EmpAttendance.Domain.DTO.TypeAttendance
{
    public record TypeAttendanceResponseDto(
    int Id,
    string Code,
    string Title,
    bool Flag
);
    public record TypeAttendanceCreateDto(
        string Code,
        string Title,
        bool Flag
    );

    public record TypeAttendanceDto(int Id, string Title, string Code, string? Notes);
}