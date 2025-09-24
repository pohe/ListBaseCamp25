
List<int> listOfInt = new List<int>();
listOfInt.Add(4);
listOfInt.Add(12);//0
listOfInt.Add(9);//1

// Case 1
// Console.WriteLine($"Case 1: Element with index 1 is {listOfInt[1]}");

// Case 2
// Console.WriteLine($"Case 2: List contains {listOfInt.Count} elements");

listOfInt.Add(5);//2
listOfInt.Add(22);//3

// Case 3
// Console.WriteLine($"Case 3: Element with index 3 is {listOfInt[3]}");

listOfInt.RemoveAt(0);

// Case 4
// Console.WriteLine($"Case 4: Element with index 3 is {listOfInt[3]}");



listOfInt.Clear();
listOfInt.Add(14);
listOfInt.Add(87);
listOfInt.Add(62);
listOfInt.Add(21);
listOfInt.Add(40);
listOfInt.Add(3);

// Case 5: Add code that prints out 
// all the elements in the list



// Case 6: Add code that finds the 
// sum of the elements in the list, and prints the result


// [DIFFICULT]
// Case 7: Add code that finds the smallest  
// element in the list, and prints the result
// Tip: Think in detail about how you would do this manually
int smallest = listOfInt[0];
//foreach (int element in listOfInt)
//{
//    if(element<smallest)
//    {
//        smallest = element;
//    }
//}
int positionOfSmallest = 0; 
for(int index =0; index<listOfInt.Count; index++)
{
    if (listOfInt[index]<smallest )
    {

        smallest = listOfInt[index];
        positionOfSmallest = index;
    }
}

Console.WriteLine($"Det mindste element i listen er {smallest} som er på plads {positionOfSmallest} ");





// [(maybe) DIFFICULT]
// Case 8: Add code that sorts the content of the list.
// Tip: Think before you code...

