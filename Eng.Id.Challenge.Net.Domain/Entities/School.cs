using Eng.Id.Challenge.Net.Domain.Enum;
using System;

namespace Eng.Id.Challenge.Net.Domain.Entities
{
    public class School : BaseEntity
    {
        public School()
        {
        }

        public School(string name, City city, string address, double percenrageOfBrazilians, int averagePerRoom,
                TimeSpan classDuration, string description, string[] imagesUrl, string[] whyPayFromID, string[] whyStudyAtThisSchool, string video, SchoolCategory category)
        {
            Name = name;
            City = city;
            Address = address;
            PercenrageOfBrazilians = percenrageOfBrazilians;
            AveragePerRoom = averagePerRoom;
            ClassDuration = classDuration;
            Description = description;
            ImagesUrl = imagesUrl;
            WhyPayFromID = whyPayFromID;
            WhyStudyAtThisSchool = whyStudyAtThisSchool;
            Video = video;
            Category = category;
        }

        private string name;

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("School ​​name cannot be null");
                name = value;
            }
        }

        private SchoolCategory category;

        public SchoolCategory Category
        {
            get { return category; }
            set { category = value; }
        }

        private string address;

        public string Address
        {
            get { return address; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Addrees cannot be null");

                address = value;
            }
        }

        private string logoUrl;

        public string LogoUrl
        {
            get { return logoUrl; }
            set { logoUrl = value; }
        }

        public int CityId { get; set; }
        private City city;

        public City City
        {
            get { return city; }
            set { city = value; }
        }

        private double percentageOfBrazilians;

        public double PercenrageOfBrazilians
        {
            get
            {
                return percentageOfBrazilians;
            }
            set
            {
                percentageOfBrazilians = value;
            }
        }

        private int averagePerRoom;

        public int AveragePerRoom
        {
            get
            {
                return averagePerRoom;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Must have at least one student");

                averagePerRoom = value;
            }
        }

        private TimeSpan classDuration;

        public TimeSpan ClassDuration
        {
            get { return classDuration; }
            set
            {
                if (value.TotalMinutes < 30)
                    throw new ArgumentException("Class duration should be longer than 30 min");

                classDuration = value;
            }
        }

        private string description;

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Description cannot be null");

                description = value;
            }
        }

        private string[] imagesUrl;

        public string[] ImagesUrl
        {
            get { return imagesUrl; }
            set { imagesUrl = value; }
        }

        private string[] whyBuyFromID;

        public string[] WhyPayFromID
        {
            get { return whyBuyFromID; }
            set { whyBuyFromID = value; }
        }

        private string[] whyStudyAtThisSchool;

        public string[] WhyStudyAtThisSchool
        {
            get { return whyStudyAtThisSchool; }
            set { whyStudyAtThisSchool = value; }
        }

        private string video;

        public string Video
        {
            get { return video; }
            set { video = value; }
        }
    }
}