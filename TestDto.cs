namespace EnumsIgnoredBehaviour;

public class TestDto
{
    public required string Name { get; set; }
    public required int Count { get; set; }
    public required Status StatusEnum { get; set; }
}

public enum Status
{
    Pending,
    Active,
    Inactive
}
