/// <summary>
/// Tests of RandomElementOfCollection.
/// </summary>
public class RandomElementTests
{
    /// <summary>
    /// The element keeps its type for lists and arrays.
    /// </summary>
    [Fact]
    public void ElementKeepsItsType()
    {
        int fromList = RandomHelper.RandomElementOfCollection(new List<int> { 7 });
        char fromArray = RandomHelper.RandomElementOfCollection(new[] { 'q' });
        Assert.Equal(7, fromList);
        Assert.Equal('q', fromArray);
    }
}
