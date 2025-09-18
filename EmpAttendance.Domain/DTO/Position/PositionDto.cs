namespace EmpAttendance.Domain.DTO.Position
{

    public record PositionResponseDto(
        int Id,
        string Title,
        decimal RateHour
    );

    public record PositionCreateDto(string Title, decimal RateHour);
    public record PositionUpdateDto(int Id, string Title, decimal RateHour);


    /* Справочник должностей, который приходит извне */
    public record PositionDto(int Id, string Title, decimal RateHour);

    /* Результат работы формы */


    public class WorkerEditorResult
    {
        /* Поля сотрудника */
        public string Name { get; init; } = "";
        public string? Address { get; init; }
        public DateTime Employment { get; init; }

        /* Если пользователь выбрал существующую должность */
        public int? SelectedPositionId { get; init; }

        /* Если ввёл новую должность */
        public string? NewPositionTitle { get; init; }
        public decimal? NewPositionRate { get; init; }
    }
}