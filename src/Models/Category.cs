using Nove.DataAccess;
using Nove.Helpers;

namespace Nove.Models
{
    public class Category
    {
        private string _name;
        public int CategoryId { get; set; }
        public int ProductCount { get; set; }

        public string CategoryName
        {
            get { return _name; }
            set
            {
                if (!Validator.HasText(value, 60)) throw new NoveException("Category name is required (max 60 characters).");
                _name = value.Trim();
            }
        }

        public override string ToString() { return CategoryName; }
    }
}
