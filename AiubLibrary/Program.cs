using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiubLibrary
{
    public class LibraryItem
    {
        public string Title { get; set; }
        public int ItemId { get; set; }
        public bool IsAvailable { get; set; }

        public LibraryItem(string title, int itemId, bool isAvailable)
        {
            Title = title;
            ItemId = itemId;
            IsAvailable = isAvailable;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"ItemId: {ItemId}");
            Console.WriteLine($"Available: {IsAvailable}");

        }
    }

    public class Book : LibraryItem
    {
        public string Author { get; set; }

        public Book(string title, int itemId, bool isAvailable, string author)

            : base(title,itemId,isAvailable)
        {
            Author = author;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Author: {Author}");
        }
    }


       
    }











