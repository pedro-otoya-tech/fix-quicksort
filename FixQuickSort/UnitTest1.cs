namespace FixQuickSort;

public class QuickSorterTests
{
    private readonly QuickSorter _sut = new();

    [Fact]
    public void Sort_AlreadySortedArray_RemainsUnchanged()
    {
        int[] arr = [1, 2, 3, 4, 5];
        _sut.Sort(arr);
        Assert.Equal([1, 2, 3, 4, 5], arr);
    }

    [Fact]
    public void Sort_ReverseSortedArray_ReturnsSortedArray()
    {
        int[] arr = [5, 4, 3, 2, 1];
        _sut.Sort(arr);
        Assert.Equal([1, 2, 3, 4, 5], arr);
    }

    [Fact]
    public void Sort_ArrayWithDuplicates_ReturnsSortedArray()
    {
        int[] arr = [4, 2, 4, 1, 2];
        _sut.Sort(arr);
        Assert.Equal([1, 2, 2, 4, 4], arr);
    }

    [Fact]
    public void Sort_AllSameElements_RemainsUnchanged()
    {
        int[] arr = [7, 7, 7, 7];
        _sut.Sort(arr);
        Assert.Equal([7, 7, 7, 7], arr);
    }

    [Fact]
    public void Sort_MixedNegativeAndPositive_ReturnsSortedArray()
    {
        int[] arr = [3, -2, 0, -5, 1];
        _sut.Sort(arr);
        Assert.Equal([-5, -2, 0, 1, 3], arr);
    }

    [Fact]
    public void Sort_SingleElement_RemainsUnchanged()
    {
        int[] arr = [42];
        _sut.Sort(arr);
        Assert.Equal([42], arr);
    }

    [Fact]
    public void Sort_TwoElements_ReturnsSortedArray()
    {
        int[] arr = [2, 1];
        _sut.Sort(arr);
        Assert.Equal([1, 2], arr);
    }

    [Fact]
    public void Sort_EmptyArray_DoesNotThrow()
    {
        int[] arr = [];
        _sut.Sort(arr);
        Assert.Empty(arr);
    }

    [Fact]
    public void Sort_NullArray_DoesNotThrow()
    {
        _sut.Sort(null!);
    }
}
