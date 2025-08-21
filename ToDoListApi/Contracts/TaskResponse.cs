namespace ToDoListApi.Contracts
{
    public record TaskResponse(Guid Id, DateOnly TaskDate, string TaskName, bool IsCompleted);
}
