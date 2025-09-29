


static void pushZerosToEnd(int[] arr)
{

    // the counter will be left behind once we find the 0 so that the next non-zero element can be swapped with it.
    int count = 0;

    for (int i = 0; i < arr.Length; i++)
    {

        // If the current element is non-zero
        if (arr[i] != 0)
        {

            // Swap the current element with
            // the 0 at index 'count'
            int temp = arr[i];
           
            arr[i] = arr[count];
            
            arr[count] = temp;

            // Move 'count' pointer to 
            // the next position
            count++;
        }
    }
}



    int[] arr = { 1, 2, 0, 4, 3, 0, 5, 0 };
    pushZerosToEnd(arr);
    foreach (int num in arr)
    {
        Console.Write(num + " ");
   }
