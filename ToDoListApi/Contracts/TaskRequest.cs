namespace ToDoListApi.Contracts
{
    public record TaskRequest(DateOnly TaskDate, string TaskName, bool IsCompleted);
}
