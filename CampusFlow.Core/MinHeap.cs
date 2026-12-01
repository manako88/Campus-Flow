using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusFlow.Core
{
    public class HeapItem
    {
        public string Location { get; set; }
        public double Distance { get; set; }

        public HeapItem(string location, double distance)
        {
            Location = location;
            Distance = distance;
        }
    }
        public class MinHeap
        {
        //private List<HeapItem> items = new List<HeapItem>();
        private readonly List<HeapItem> items = new List<HeapItem>();
        //prevents from accidentally replacing the entire list with another list after initialization


        public void Insert(HeapItem item)
            {
            //This prevents someone from accidentally inserting a null heap item
            ArgumentNullException.ThrowIfNull(item);
            // Add the new item at the end
            items.Add(item);
           //why end becz every level must completed from LtoR

                
                int currentIndex = items.Count - 1;

                // Keep moving upward while it has a parent
                while (currentIndex > 0)
                {
                    //This calculates the parent's position in our array.
                    int parentIndex = (currentIndex - 1) / 2;
                //i-1/2

                    // Check if the child has a smaller distance
                    if (items[currentIndex].Distance < items[parentIndex].Distance)
                    //compare distances, not location names.
                    {
                        // Swap child and parent
                        HeapItem temp = items[currentIndex];
                        items[currentIndex] = items[parentIndex];
                        items[parentIndex] = temp;

                        // Continue from the parent's old position
                        currentIndex = parentIndex;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            //removes and returns the minimum item
            public HeapItem ExtractMin()
            {
                // Check if heap is empty
                if (items.Count == 0)
                {
                    return null;
                }

                // Store the smallest item (root)
                HeapItem minItem = items[0];

                // Move the last item to the root
                items[0] = items[items.Count - 1];

                // Remove the last position
                items.RemoveAt(items.Count - 1);

                // Start bubbling down from root
                int currentIndex = 0;

                while (true)
                {
                    int leftChild = 2 * currentIndex + 1;
                    int rightChild = 2 * currentIndex + 2;

                    int smallestIndex = currentIndex;

                    // Check left child
                    if (leftChild < items.Count &&
                        items[leftChild].Distance < items[smallestIndex].Distance)
                    {
                        smallestIndex = leftChild;
                    }

                    // Check right child
                    if (rightChild < items.Count &&
                        items[rightChild].Distance < items[smallestIndex].Distance)
                    {
                        smallestIndex = rightChild;
                    }

                    // If current item is already smallest, stop
                    if (smallestIndex == currentIndex)
                    {
                        break;
                    }

                    // Swap current item with smaller child
                    HeapItem temp = items[currentIndex];
                    items[currentIndex] = items[smallestIndex];
                    items[smallestIndex] = temp;

                    // Continue from the child's position
                    currentIndex = smallestIndex;
                }

                return minItem;
            }
            // look at min distance without removing it
            public HeapItem Peek()
            {
                if (items.Count == 0)
                {
                    return null;
                }

                return items[0];
            }
        }
    }
