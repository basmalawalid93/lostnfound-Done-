using System;
using System.Collections.Generic;

namespace lostnfound
{
    public class GenericQueue<T>
    {
        private class QueueNode
        {
            public T Data;
            public QueueNode? Next;

            public QueueNode(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private QueueNode? front;
        private QueueNode? rear;
        public int Count { get; private set; }

        public bool IsEmpty()
        {
            return front == null;
        }

        public void Enqueue(T item)
        {
            if (item == null)
            {
                return;
            }

            QueueNode newNode = new QueueNode(item);
            if (rear == null)
            {
                front = rear = newNode;
            }
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }
            Count++;
        }

        public T? Dequeue()
        {
            if (IsEmpty() || front == null)
            {
                return default;
            }

            T item = front.Data;
            front = front.Next;

            if (front == null)
            {
                rear = null;
            }

            Count--;
            return item;
        }

        public T? Peek()
        {
            if (IsEmpty() || front == null)
            {
                return default;
            }

            return front.Data;
        }

        public void Clear()
        {
            front = rear = null;
            Count = 0;
        }

        public List<T> GetAllItems()
        {
            List<T> items = new List<T>();
            QueueNode? current = front;
            while (current != null)
            {
                items.Add(current.Data);
                current = current.Next;
            }
            return items;
        }
    }
}