namespace EmpAttendance.Domain.DTO.Attendance
{
    public record AttendanceTableCellDto(int Day, string Mark, double Hours, string ColorHex, int AttendanceId);
}