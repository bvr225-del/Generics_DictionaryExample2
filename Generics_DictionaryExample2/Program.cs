using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics_DictionaryExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int,string> Dic = new Dictionary<int,string>();
            Dic.Add(1,"HYDERABAD" );
            Dic.Add(2, "DELHI");
            Dic.Add(5, "MUMBAI");
            Dic.Add(4, "BANGALORE");
            Dic.Add(7, "LUCKNOW");
            Dic.Add(8, "CHENNAI");
            Dic.Add(3, "AHMEDABAD");
            Dic.Add(6, "VIZAG");
            Console.WriteLine("==============dictionary example starts here=================");
            foreach (KeyValuePair<int, string> kv in Dic)
            {
                Console.WriteLine(kv.Key + " - " + kv.Value);
            }
            Console.WriteLine("==============dictionary example ends here=================");



            SortedDictionary<int, string> SortDic = new SortedDictionary<int, string>();
            SortDic.Add(1, "HYDERABAD");
            SortDic.Add(2, "DELHI");
            SortDic.Add(5, "MUMBAI");
            SortDic.Add(4, "BANGALORE");
            SortDic.Add(7, "LUCKNOW");
            SortDic.Add(8, "CHENNAI");
            SortDic.Add(3, "AHMEDABAD");
            SortDic.Add(6, "VIZAG");

            Console.WriteLine("==============sorteddictionary example starts here=================");

            foreach (KeyValuePair<int, string> kv in SortDic)
            {
                Console.WriteLine(kv.Key + " - " + kv.Value);
            }
            Console.WriteLine("==============sorteddictionary example ends here=================");

            Dictionary<int,int> intDic= new Dictionary<int,int>();
            intDic.Add(1, 100);
            intDic.Add(2, 300);
            intDic.Add(4, 500);
            intDic.Add(5, 200);
            intDic.Add(3, 100);
            intDic.Add(7, 400);
            intDic.Add(6, 600);
            intDic.Add(9, 800);
            intDic.Add(10, 700);
            intDic.Add(8, 900);
            intDic.Add(11, 100);

            Console.WriteLine("===============dictionary<int,int> example starts here=========================");
            foreach(KeyValuePair<int,int> kv in intDic)
            {
                Console.WriteLine(kv.Key+" - "+kv.Value);
            }

            Console.WriteLine("===============dictionary<int,int> example ends here=========================");

            SortedDictionary<int, int> intSortDic = new SortedDictionary<int, int>();
            intSortDic.Add(1, 100);
            intSortDic.Add(2, 300);
            intSortDic.Add(4, 500);
            intSortDic.Add(5, 200);
            intSortDic.Add(3, 100);
            intSortDic.Add(7, 400);
            intSortDic.Add(6, 600);
            intSortDic.Add(9, 800);
            intSortDic.Add(10, 700);
            intSortDic.Add(8, 900);
            intSortDic.Add(11, 100);

            Console.WriteLine("===============sorteddictionary<int,int> example starts here=========================");
            foreach(KeyValuePair<int,int> kv in intSortDic)
            {
                Console.WriteLine(kv.Key + " - " + kv.Value);
            }
            Console.WriteLine("===============sorteddictionary<int,int> example ends here=========================");

            Console.ReadLine();



        }
    }
}
/* out put:
 * ==============dictionary example starts here=================
1 - HYDERABAD
2 - DELHI
5 - MUMBAI
4 - BANGALORE
7 - LUCKNOW
8 - CHENNAI
3 - AHMEDABAD
6 - VIZAG
==============dictionary example ends here=========================
==============sorteddictionary example starts here=================
1 - HYDERABAD
2 - DELHI
3 - AHMEDABAD
4 - BANGALORE
5 - MUMBAI
6 - VIZAG
7 - LUCKNOW
8 - CHENNAI
==============sorteddictionary example ends here=====================
===============dictionary<int,int> example starts here================
1 - 100
2 - 300
4 - 500
5 - 200
3 - 100
7 - 400
6 - 600
9 - 800
10 - 700
8 - 900
11 - 100
===============dictionary<int,int> example ends here=====================
===============sorteddictionary<int,int> example starts here=============
1 - 100
2 - 300
3 - 100
4 - 500
5 - 200
6 - 600
7 - 400
8 - 900
9 - 800
10 - 700
11 - 100
===============sorteddictionary<int,int> example ends here=====================
*/