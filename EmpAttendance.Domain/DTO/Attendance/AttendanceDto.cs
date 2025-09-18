namespace EmpAttendance.Domain.DTO.Attendance{
public record AttendanceResponseDto(int Id, DateTime DateWork, double HourWork, string TypeCode, string WorkerName, string Position);

public record AttendanceCreateDto(int WorkerId, DateTime DateWork, double HourWork, int TypeAttendanceId);
}