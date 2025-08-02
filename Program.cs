
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace BinaryTree_Impelemention
{

    public class BinaryNode<T> {
    
    public T Value {  get; set; }   

        public BinaryNode<T> LeftNode { get; set; }

        public BinaryNode<T> RightNode { get; set; }

        public BinaryNode(T value   )
        {
            Value = value;
            LeftNode = null;
            RightNode = null;


        }




    }

    public class BinaryTree<T> {
    
    BinaryNode<T>Root { get;  set; }

        public BinaryTree()
        {

            Root = null;
        }
        public void InsertNod(T value)
        {
            var Newnode= new BinaryNode<T>(value);


            if (Root == null) { 
            
            Root = Newnode;
                return;
            
            }
            Queue<BinaryNode<T>> queue = new Queue<BinaryNode<T>>();
            queue.Enqueue(Root);

            while (queue.Count > 0)
            {
                var current= queue.Dequeue();

                if (current.LeftNode == null)
                {

                    current.LeftNode = Newnode; 
                    break;
                }
                else
                {
                    queue.Enqueue(current.LeftNode);
                }

                if (current.RightNode == null)
                {


                    current.RightNode = Newnode;
                    break;

                }
                else
                {

                    queue.Enqueue(current.RightNode);
                }

            }


        }
        public void PrintTree()
        {
            PrintTree(Root, 0);
        }
        private void PrintTree(BinaryNode<T> root, int space)
        {
            int COUNT = 10;  // Distance between levels to adjust the visual representation
            if (root == null)
                return;


            space += COUNT;
            PrintTree(root.RightNode, space); // Print right subtree first, then root, and left subtree last


            Console.WriteLine();
            for (int i = COUNT; i < space; i++)
                Console.Write(" ");
            Console.WriteLine(root.Value); // Print the current node after space


            PrintTree(root.LeftNode, space); // Recur on the left child
        }
        private void PreOrderTraversal(BinaryNode<T> node)
        {
            /*
              PreOrder Traversal visits the current node before its child nodes. 
              The process for PreOrder Traversal is as follows:


                 - Visit the current node.
                 - Recursively perform PreOrder Traversal of the left subtree.
                 - Recursively perform PreOrder Traversal of the right subtree.
            */


            if (node != null)
            {
                Console.Write(node.Value + " ");
                PreOrderTraversal(node.LeftNode);
                PreOrderTraversal(node.RightNode);
            }
        }


        public void PreOrderTraversal()
        {
            PreOrderTraversal(Root);
            Console.WriteLine();
        }

       private void PostOrder(BinaryNode<T> node)
        {
          
            if (node != null) { 
            
            PostOrder(node.LeftNode);

              

                PostOrder(node.RightNode);

                Console.Write(node.Value + " ");

            }

        } 
        public void PostOrder()
        {

            PostOrder(Root);
            Console.WriteLine();
        }

        private void InOrder(BinaryNode<T> node)
        {
            if (node != null)
            {

                InOrder(node.LeftNode);
                Console.Write(node.Value + " ");
                InOrder(node.RightNode);

            }

        }

        public void InOrder()
        {

            InOrder(Root);
        }

    }





    internal class Program
    {






        static void Main(string[] args)
        {
            var BinaryTree=new BinaryTree<int>();

            BinaryTree.InsertNod(5);
            BinaryTree.InsertNod(10);
            BinaryTree.InsertNod(6);
            BinaryTree.InsertNod(7);
            BinaryTree.InsertNod(18);
            BinaryTree.InsertNod(19);
            BinaryTree.InsertNod(20);

            BinaryTree.PrintTree();

            Console.WriteLine("PrOrder Travesal (Root->Left -> Right Node) : ");
            BinaryTree.PreOrderTraversal();

            Console.WriteLine("Post Order Travesal (left->Right->Root ): ");

            BinaryTree.PostOrder();

            Console.WriteLine("In Order Traversal in Tree Data Structure (Left->Root->Right) :");

            BinaryTree.InOrder();
        }
    }
}
