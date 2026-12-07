using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BST_in_C_Sharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node.Add_node(27);
            Node.Add_node(31);
            Node.Add_node(10);
            Node.Add_node(8);
            Node.Add_node(29);
            Node.Add_node(45);
            Console.WriteLine(Node.root.left.data) ;
        }
    }
}
