using System;

namespace Demo.Api.Function
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; } // Added optional description
    }
}
