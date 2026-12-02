using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Assiment5
{
    public enum Genre { Fiction=1, NonFiction, Science }











    public class Book
    {

        public Genre Genre1 { get; set; }



        private string password = "secret";
        internal int copiesInStock = 5;

        public string Title;

        

    }
}
