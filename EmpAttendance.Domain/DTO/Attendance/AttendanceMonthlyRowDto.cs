namespace EmpAttendance.Domain.DTO.Attendance
{
    public record AttendanceMonthlyRowDto(
    int WorkerId,
    string WorkerName,
    string Position,
    IReadOnlyList<AttendanceTableCellDto> DayValues 
);
}