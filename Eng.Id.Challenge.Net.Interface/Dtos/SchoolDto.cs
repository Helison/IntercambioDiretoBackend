using System;

namespace Eng.Id.Challenge.Net.Interface.Dtos
{
    public class SchoolDto : BaseDto
    {
        public string Name { get; set; }
        public string LogoUrl { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public double PercenrageOfBrazilians { get; set; }
        public int AveragePerRoom { get; set; }
        public TimeSpan ClassDuration { get; set; }
        public string Description { get; set; }
        public string[] ImagesUrl { get; set; }
        public string[] WhyPayFromID { get; set; }
        public string[] WhyStudyAtThisSchool { get; set; }
        public string Video { get; set; }
    }
}