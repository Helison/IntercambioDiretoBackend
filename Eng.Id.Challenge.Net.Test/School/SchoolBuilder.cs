using Bogus;
using Eng.Id.Challenge.Net.Domain.Entities;
using System;

namespace Eng.Id.Challenge.Net.Test.School
{
    public class SchoolBuilder
    {
        private Faker faker;
        private string name;
        private City city;
        private string address;
        private double percenrageOfBrazilians;
        private int averagePerRoom;
        private TimeSpan classDuration;
        private string description;
        private string[] imagesUrl;
        private string[] whyPayFromID;
        private string[] whyStudyAtThisSchool;
        private string video;

        public SchoolBuilder()
        {
            faker = new Faker();
            name = faker.Random.Word();
            city = new City();
            address = faker.Address.FullAddress();
            percenrageOfBrazilians = faker.Random.Double();
            averagePerRoom = faker.Random.Int(1, 100);
            classDuration = new TimeSpan(0, 40, 0);
            description = faker.Random.Word();
            imagesUrl = faker.Random.WordsArray(3);
            whyPayFromID = faker.Random.WordsArray(2);
            whyStudyAtThisSchool = faker.Random.WordsArray(1);
            video = faker.Random.Word();
        }

        public SchoolBuilder WithAveragePerRoom(int average)
        {
            averagePerRoom = average;
            return this;
        }

        public SchoolBuilder WithClassDuration(int temp)
        {
            classDuration = new TimeSpan(0, temp, 0);
            return this;
        }

        public SchoolBuilder WithAddress(string address)
        {
            this.address = address;
            return this;
        }

        public SchoolBuilder WithDescription(string desc)
        {
            description = desc;
            return this;
        }

        public static SchoolBuilder New()
        {
            return new SchoolBuilder();
        }

        public SchoolBuilder WithpercenrageOfBrazilians(double percen)
        {
            percenrageOfBrazilians = percen;
            return this;
        }

        public SchoolBuilder WithName(string name)
        {
            this.name = name;
            return this;
        }

        public SchoolBuilder WithCity(City city)
        {
            this.city = city;
            return this;
        }

        public Domain.Entities.School Build()
        {
            return new Domain.Entities.School(name, new City(), address, percenrageOfBrazilians, averagePerRoom,
                classDuration, description, imagesUrl, whyPayFromID, whyStudyAtThisSchool, video, Domain.Enum.SchoolCategory.Smart);
        }
    }
}