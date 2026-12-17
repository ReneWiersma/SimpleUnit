using SoftwareMadeSimple;

namespace SimpleUnitTests;

/// <summary>
/// Tests for the Unit struct.
/// </summary>
public class UnitTests
{
    /// <summary>
    /// Test that Unit can be instantiated.
    /// </summary>
    [Test]
    public async Task ShouldInstantiateUnit()
    {
        var unit = new Unit();
        await Assert.That(unit.GetType().Name).IsEqualTo("Unit");
    }
}
