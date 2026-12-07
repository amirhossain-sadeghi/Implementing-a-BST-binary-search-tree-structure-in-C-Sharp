using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BST_in_C_Sharp
{
    internal class Node
    {
        public static Node root;

        public int data;
        public Node right;
        public Node left;


        public static void Add_node(int Item)
        {
            Node n1 = new Node();
            n1.data = Item;
            n1.left = null;
            n1.right = null;
            if (root == null)
            {
                root = n1;
            }
            else
            {
                Node q = null;
                Node p = root;
                while (p !=null)
                {
                    q = p;
                    if (Item>p.data)
                    {
                        p = p.right;
                    }
                    else if (Item<p.data)
                    {
                        p = p.left;
                    }
                }
                if (Item>q.data)
                {
                    q.right = n1;
                }
                else
                {
                    q.left = n1;
                }
            }
        }
    }
}
