using System;
using System.Text;

// --- creamos la clase Nodo ---
public class Node<T>//La <T> indica que es una clase generica, recibe cualquier tipo de dato
{
    public T Data { get; set; }
    public Node<T> Next { get; set; }

    public Node(T data)
    {
        this.Data = data;
        this.Next = null; // inicia en null
    }
}

// --- Clase queue Circular ---
public class CircularQueue<T>
{
    private Node<T> head;

    public CircularQueue()
    {
        this.head = null;// head inicia en null
    }

    public bool IsEmpty()//revisa si hay algo en la cola
    {
        return this.head == null;// Si head es null, la cola está vacía
    }

    public void Enqueue(T data)//agrega datos
    {
        Node<T> newNode = new Node<T>(data);

        if (IsEmpty())
        {
            this.head = newNode;//
            newNode.Next = newNode; // Apunta a sí mismo para formar el círculo
        }
        else
        {
            Node<T> h = this.head;//creamos una copia de head
            // Mientras h.Next no apunte a head, avanza al siguiente nodo
            while (h.Next != this.head)
            {
                h = h.Next;
            }
            // Ahora 'h' es el último nodo
            h.Next = newNode;        // El último nodo apunta al nuevo nodo
            newNode.Next = this.head; // El nuevo apunta a head para mantener la circularidad
        }
    }

    public T Dequeue()
    {
        if (IsEmpty())
        {
            //si en la cola no hay nada se lanza una excepcion
            throw new InvalidOperationException("La cola está vacía");
        }

        T data = this.head.Data;

        if (this.head.Next == this.head) // Si solo hay un nodo
        {
            this.head = null; // Se borra el único nodo
        }
        else
        {
            Node<T> h = this.head;//creamos una copia de head
            // Avanza hasta el último nodo
            while (h.Next != this.head)//si el siguien te de h no es head avanza hasta que el siguiente sea head
            {
                h = h.Next;
            }
            // El siguiente del último nodo ahora es el segundo nodo
            h.Next = this.head.Next;//el ultimo nodo apunta al segundo noso
            // Actualizamos head al segundo nodo, eliminando el primero
            this.head = this.head.Next;//ahora head es el segundo nodo
        }
        return data;
    }

    public void Mostrar()
    {
        if (IsEmpty())
        {
            Console.WriteLine("La cola está vacía");
            return;
        }

        Node<T> h = this.head;
        // Un bucle do-while es perfecto para listas circulares
        do
        {
            Console.Write(h.Data + " -> ");
            h = h.Next;
        } while (h != this.head);

        Console.WriteLine("Vuelve al inicio");
    }

    public T Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("La cola está vacía");
        }
        return this.head.Data;
    }
}

// --- Clase principal para ejecutar el programa ---
public class Program
{
    public static void Main(string[] args)
    {
        // La cola ahora es de tipo 'int'
        CircularQueue<int> myQueue = new CircularQueue<int>();

        myQueue.Enqueue(1);
        myQueue.Enqueue(2);
        myQueue.Enqueue(3);
        myQueue.Mostrar(); // Mostramos la lista que representa la cola

        Console.WriteLine("Elemento desencolado: " + myQueue.Dequeue());
        myQueue.Mostrar(); // Mostramos la lista de nuevo

        Console.WriteLine("Primer elemento: " + myQueue.Peek()); // Mostramos el primer elemento
    }
}
