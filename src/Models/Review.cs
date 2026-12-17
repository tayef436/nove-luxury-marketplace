using System;
using Nove.DataAccess;

namespace Nove.Models
{
    public class Review
    {
        private int _rating;
        private string _comment;

        public int ReviewId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public DateTime ReviewDate { get; set; }

        public int Rating
        {
            get { return _rating; }
            set
            {
                if (value < 1 || value > 5) throw new NoveException("Please choose a rating from 1 to 5 stars.");
                _rating = value;
            }
        }

        public string Comment
        {
            get { return _comment; }
            set
            {
                if (value != null && value.Length > 500) throw new NoveException("Comment is too long (max 500 characters).");
                _comment = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }
    }
}
