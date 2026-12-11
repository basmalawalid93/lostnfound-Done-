using System;
using System.Collections.Generic;

namespace lostnfound
{
    public class GenericStack<T>
    {
        private class StackNode
        {
            public T Data;
            public StackNode? Next;

            public StackNode(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private StackNode? top;
        public int Count { get; private set; }

        public bool IsEmpty()
        {
            return top == null;
        }

        public void Push(T item)
        {
            if (item == null)
            {
                return;
            }

            StackNode newNode = new StackNode(item);
            newNode.Next = top;
            top = newNode;
            Count++;
        }

        public T? Pop()
        {
            if (IsEmpty() || top == null)
            {
                return default;
            }

            T item = top.Data;
            top = top.Next;
            Count--;
            return item;
        }

        public T? Peek()
        {
            if (IsEmpty() || top == null)
            {
                return default;
            }

            return top.Data;
        }

        public void Clear()
        {
            top = null;
            Count = 0;
        }

        public List<T> GetAllItems()
        {
            List<T> items = new List<T>();
            StackNode? current = top;
            while (current != null)
            {
                items.Add(current.Data);
                current = current.Next;
            }
            return items;
        }
    }
}