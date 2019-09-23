using System;

namespace Eng.Id.Challenge.Net.Domain.Entities
{
    public class City : BaseEntity
    {
        private string name;

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("City ​​name cannot be null");
                name = value;
            }
        }

        public int CountryId { get; set; }
        public Country Country { get; set; }
    }
}