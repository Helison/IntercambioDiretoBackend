using System;
using System.Collections.Generic;
using System.Linq;

namespace Eng.Id.Challenge.Net.Domain.Entities
{
    public class Country : BaseEntity
    {
        private string name;

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Country ​​name cannot be null");
                name = value;
            }
        }

        private IEnumerable<City> city;

        public IEnumerable<City> Cities
        {
            get { return city; }
            set
            {
                city = value;
            }
        }
    }
}