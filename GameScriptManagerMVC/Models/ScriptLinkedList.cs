using GameScriptManagerMVC.Models;
using System.Collections.Generic;

namespace GameScriptManagerMVC.Models
{
    public class ScriptLinkedList
    {
        private Node? head;

        public void AddNode(int number, string text)
        {
            Node newNode = new Node(number, text);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }

        // Bubble Sort by StoryNumber
        public void Sort()
        {
            if (head == null) return;

            bool swapped;
            do
            {
                swapped = false;
                Node? current = head;

                while (current != null && current.Next != null)
                {
                    if (current.StoryNumber > current.Next.StoryNumber)
                    {
                        // Swap values
                        int tempNum = current.StoryNumber;
                        string tempText = current.StoryText;

                        current.StoryNumber = current.Next.StoryNumber;
                        current.StoryText = current.Next.StoryText;

                        current.Next.StoryNumber = tempNum;
                        current.Next.StoryText = tempText;

                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        public List<string> GetAllStories()
        {
            List<string> stories = new();
            Node? current = head;
            while (current != null)
            {
                stories.Add($"{current.StoryNumber}. {current.StoryText}");
                current = current.Next;
            }
            return stories;
        }
    }
}
