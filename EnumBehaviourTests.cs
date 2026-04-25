namespace EnumsIgnoredBehaviour;

public class EnumBehaviourTests
{
    [Theory]
    [InlineData(Status.Pending)]
    [InlineData(Status.Active)]
    [InlineData(Status.Inactive)]
    public async Task Verify_includes_all_properties_including_enum(Status status)
    {
        // Arrange
        var dto = new TestDto
        {
            Name = "TestName",
            Count = 42,
            StatusEnum = status
        };

        // Act & Assert
        await Verify(dto).UseParameters(status);
    }
}
