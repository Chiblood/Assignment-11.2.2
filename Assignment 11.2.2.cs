/* Assignment 11.2.2.cs
Given the head of a singly linked list, reverse the list, and return the reversed list.

Example 1: 
Input: head = [1,2,3,4,5]
Output: [5,4,3,2,1]

Example 2:
Input: head = [1,2]
Output: [2,1]

Example 3:
Input: head = []
Output: []
*/
namespace Assignment_11._2._2
{
    internal class Program
    {
        /// <summary>
        /// Reverses a singly linked list and print the original and reversed lists.
        /// </summary>
        /// <param name="head"></param>
        /// <returns></returns>
        static ListNode ReverseList(ListNode head)
        {
            // Print original list
            Console.WriteLine("Original list:");
            ListNode temp = head;
            while (temp != null)
            {
                Console.Write(temp.val + " ");
                temp = temp.next;
            }
            Console.WriteLine();

            // Initialize previous and current pointers
            ListNode prev = null;
            ListNode current = head;

            // Iterate through the list and reverse the links
            while (current != null)
            {
                ListNode nextTemp = current.next; // Store next node
                current.next = prev;               // Reverse the link
                prev = current;                    // Move prev to current
                current = nextTemp;                // Move to next node
            }

            // Print reversed list
            Console.WriteLine("Reversed list:");
            ListNode currentPrint = prev;
            while (currentPrint != null)
            {
                Console.Write(currentPrint.val + " ");
                currentPrint = currentPrint.next;
            }
            Console.WriteLine();

            return prev; // New head of the reversed list
        }
        // Definition for singly-linked list node.
        public class ListNode
        {
            public int val;
            public ListNode next;

            public ListNode(int val = 0, ListNode next = null)
            {
                this.val = val;
                this.next = next;
            }
        }

        static void Main(string[] args)
        {
            // Example usage:
            ListNode head = new ListNode(1, new ListNode(2, new ListNode(3, new ListNode(4, new ListNode(5)))));
            ListNode reversedHead = ReverseList(head);
        }
    }
}