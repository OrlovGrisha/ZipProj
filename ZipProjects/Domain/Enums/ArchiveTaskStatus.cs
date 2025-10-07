namespace Domain.Enums;

public enum ArchiveTaskStatus
{
    Pending,     // Задача создана, ждет обработки
    InProgress,  // Задача взята в работу, идет архивация
    Completed,   // Архив успешно создан
    Failed       // В процессе архивации произошла ошибка
}