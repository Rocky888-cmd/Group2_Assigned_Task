using System;

namespace StudentManagementSystem
{
    public class EnrollmentQueue
    {
        private string[] queue;
        private int front, rear, size;

        public EnrollmentQueue(int capacity)
        {
            queue = new string[capacity];
            front = 0;
            rear = -1;
            size = 0;
        }

        // Assigned: Balansag, Geraldine
        public void Enqueue(string studentId)
        {
            if (size == queue.Length) return;
            rear = (rear + 1) % queue.Length;
            queue[rear] = studentId;
            size++;
        }

        // Assigned: Dela Cerna, Nicole
        public string? Dequeue()
        {
            if (size == 0) return null;
            string id = queue[front];
            front = (front + 1) % queue.Length;
            size--;
            return id;
        }

        public bool IsEmpty => size == 0;
        public int Count => size;
    }
}
