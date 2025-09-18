namespace EmpAttendance.Domain.DTO.Department
{
    // Получение департамента
    public record DepartmentResponseDto(
        int Id,
        string Title
    );

    //Дерево депаратаментов 
    public record DepartmentTreeDto(
    int Id,
    string Title,
    List<DepartmentTreeDto> Children
);


    public record DepartmentCreateDto(
        string Title,
        int? ParentDepartmentId   // null - корень
    );

    public record DepartmentUpdateDto(
        int Id,
        string? Title,
        int? ParentDepartmentId
    );

    public record DepartmentLinkCreateDto(int DepartmentId, int? SuperiorDepartmentId);
}