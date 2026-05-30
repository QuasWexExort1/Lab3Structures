using System;

class Node
{
    public int Value;
    public Node Left;
    public Node Right;

    public Node(int value)
    {
        Value = value;
    }
}

class Program
{
    static void Preorder(Node p)
    {
        if (p == null) return;

        Console.WriteLine(p.Value); //корень
        Preorder(p.Left);           //левое поддерево
        Preorder(p.Right);          //правое поддерево
    }

    static void Main()
    {
        // Пример дерева:
        //       1
        //     |   |
        //    2     3
        //   |  |
        //  4   5

        Node P1 = new Node(1);
        P1.Left = new Node(2);
        P1.Right = new Node(3);
        P1.Left.Left = new Node(4);
        P1.Left.Right = new Node(5);

        Console.WriteLine("Прямой (префиксный) обход:");
        Preorder(P1);
    }
}