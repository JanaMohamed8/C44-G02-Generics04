using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4C_Adv
{
    
    internal class LibraryEngine
    {
        public static void ProcessBooks(List<Book> BList, Func<Book, string> fPtr)
        {
            if (BList.Count > 0 && fPtr is not null)
            {
                foreach (Book B in BList)
                {
                    Console.WriteLine(fPtr(B));
                }
            }
        }
    }
}
