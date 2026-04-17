using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5__shopping_cart_
{
    internal class shoppingCart : IEnumerable

    {
            List<product> products = new List<product>();
        Stack<product> history = new Stack<product>();

        public IEnumerator GetEnumerator()
        {
            foreach (var item in products)
            {
                yield return item;
            }
        }
        public void addProduct(product p)
        {
            products.Add(p);
            history.Push(p);
        }
        public void removeProduct(int id)
        {
            int removedCount = products.RemoveAll(p => p.Id == id);
            if(removedCount>0)
                Console.WriteLine($"item with id {id} is removed");
            else
            {
                Console.WriteLine("item not found");
            }
        }
        public void undoLastAction()
        {
            if(history.Count>0)
            {
                product lastadded = history.Pop();
                products.Remove(lastadded);
                Console.WriteLine($"Undo: {lastadded.Name} removed");
            }
            else
            {
                Console.WriteLine("item not found");
            }
        }
    }
}
