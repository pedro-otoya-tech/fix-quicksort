namespace FixQuickSort;

public class QuickSorter
{
    public void Sort(int[] arr)
    {
        if (arr == null || arr.Length <= 1)
            return;

        QuickSort(arr, 0, arr.Length - 1);
    }

    private void QuickSort(int[] arr, int left, int right)
    {
        int index = Partition(arr, left, right);

        if (left < index - 1)
            QuickSort(arr, left, index - 1);

        if (index < right)
            QuickSort(arr, index, right);
    }

    private int Partition(int[] arr, int left, int right)
    {
        int pivot = arr[(left + right) / 2];

        while (left <= right)
        {
            while (arr[left] < pivot) left++;
            while (arr[right] > pivot) right--;

            (arr[left], arr[right]) = (arr[right], arr[left]);
            left++;
            right--;
        }

        return left;
    }
}
