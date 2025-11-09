using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public GameObject ItemPrefab;
    public List<InventoryItem> inventoryItems = new List<InventoryItem>();
    private List<string> lastNames = new List<string> { "Smith", "Jones", "Williams", "Waters", "Nayee", "Haku", "Rodriguez", "Romero", "Abara", "Kritikos" };

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("beginning program..");

        for (int i = 0; i < 15; i++) 
        {
            int randomLastNameIndex = Random.Range(0, lastNames.Count);
            GameObject instantiatedObject = Instantiate(ItemPrefab, new Vector3(0, 0, 0), Quaternion.identity);
            InventoryItem item = instantiatedObject.GetComponent<InventoryItem>();
            item.ID = Random.Range(1000, 2000);
            item.Name = lastNames[randomLastNameIndex];
            item.Value = Random.Range(0, 10);
            item.name = item.ToString(); //to make visible in hierarchy the values
            inventoryItems.Add(item);
        }
        Debug.Log(LinearSearchByName("Smith")); //linear search for Smith


        // sort by id to test binary search
        inventoryItems.Sort((a, b) => a.ID.CompareTo(b.ID));
        int searchID = inventoryItems[2].ID; // example: search for the 3rd item’s ID
        Debug.Log($"Searching for {searchID}");
        Debug.Log(BinarySearchByID(searchID)); //binary search for Smith

        Debug.Log($"Sorting by value");
        QuickSortByValue();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Linear Search Method
    public InventoryItem LinearSearchByName(string itemName) 
    {
        for (int i = 0; i < inventoryItems.Count; i++)
        {
            InventoryItem item = inventoryItems[i];
            if (item.Name == itemName)
            {
                return item;
            }

        }
        return null; //return in not found or done
    }

    //Binary Search Method
    public InventoryItem BinarySearchByID(int targetID) 
    {
        int low = 0; //first element
        int high = inventoryItems.Count - 1; //last element

        while (low <= high)
        {
            int mid = (low + high) / 2; //define midway index
            int midID = inventoryItems[mid].ID;

            if (midID == targetID)//check middle
                return inventoryItems[mid];

            else if (midID < targetID)
            {//ignore left side; check elements to the right
                low = mid + 1;
                
            }
            else
            {//ignore the right side; search elements to the left
                high = mid - 1;
            }

        }
        return null;
    }

    //Quicksort by Value
    public void QuickSortByValue()
    {
        QuickSortRecursive(0, inventoryItems.Count - 1);
    }

    private void QuickSortRecursive(int start, int end)
    {
        if (start >= end)
        {
            return;
        }
        else
        {
            int pivot = (start + end) / 2; //define midway index as the pivot point
            int pivotValue = inventoryItems[pivot].Value;
            for (int i = start; i <= end; i++)
            {

                //check if this needs to be moved to the right
                if (i < pivot && inventoryItems[i].Value > pivotValue)
                {
                    //move this to the left of the midpoint
                    if (i != pivot - 1)
                    {
                        var tempi = inventoryItems[i];
                        inventoryItems[i] = inventoryItems[pivot - 1];
                        inventoryItems[pivot - 1] = tempi;
                    }
                    //swap the pivot down one
                    var tempPivot = inventoryItems[pivot];
                    inventoryItems[pivot] = inventoryItems[pivot - 1];
                    inventoryItems[pivot - 1] = tempPivot;
                    //now that our midpoint has moved down one, update it
                    pivot -= 1;
                    //also decrement i so this spot is checked again
                    i--;
                }
                //check if this needs to be moved to the left
                if (i > pivot && inventoryItems[i].Value < pivotValue)
                {
                    //move this to the right of the midpoint
                    if (i != pivot + 1)
                    {
                        var tempi = inventoryItems[i];
                        inventoryItems[i] = inventoryItems[pivot + 1];
                        inventoryItems[pivot + 1] = tempi;
                    }
                    //swap the pivot up one
                    var tempPivot = inventoryItems[pivot];
                    inventoryItems[pivot] = inventoryItems[pivot + 1];
                    inventoryItems[pivot + 1] = tempPivot;
                    //now that our midpoint has moved up one, update it
                    pivot += 1;
                }
            }
            //Now recursively quicksort the rest
            QuickSortRecursive(start, pivot - 1);
            QuickSortRecursive(pivot + 1, end);
        }
    }
}
