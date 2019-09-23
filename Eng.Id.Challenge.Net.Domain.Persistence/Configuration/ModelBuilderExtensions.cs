using Eng.Id.Challenge.Net.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace Eng.Id.Challenge.Net.Domain.Persistence.Configuration
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>().HasData(
                 new Country
                 {
                     Id = 1,
                     Name = "Malta"
                 }
                );

            modelBuilder.Entity<City>().HasData(
                  new City
                  {
                      Id = 1,
                      Name = "St. Julians",
                      CountryId = 1
                  }
                );

            modelBuilder.Entity<School>().HasData(
                new School()
                {
                    Id = 1,
                    Name = "Sprachcaffe Malta", 
                    LogoUrl = "https://yt3.ggpht.com/a/AGF-l78S3i1Ux1eGG0z3tIbIxi7PysTue6Gd9T1TRA=s288-c-k-c0xffffffff-no-rj-mo",
                    CityId = 1,
                    Address = "Triq Alamein Road, Pembroke, PBK 1776 Malta",
                    Category = Enum.SchoolCategory.Smart,
                    PercenrageOfBrazilians = 18,
                    AveragePerRoom = 10,
                    ClassDuration = new TimeSpan(0, 45, 0),
                    Description = File.ReadAllText("./Data/SprachcaffeDescription.id"),
                    ImagesUrl = new string[]
                    {
                        "http://www.intercambiodireto.com/image/Schools/0270/01.jpeg",
                        "http://www.intercambiodireto.com/image/Schools/0270/02.jpeg",
                        "http://www.intercambiodireto.com/image/Schools/0270/03.jpeg",
                        "http://www.intercambiodireto.com/image/Schools/0270/04.jpeg",
                        "http://www.intercambiodireto.com/image/Schools/0270/05.jpeg",
                        "http://www.intercambiodireto.com/image/Schools/0270/06.jpeg",
                        "http://www.intercambiodireto.com/image/Schools/0270/07.jpeg",
                    },
                    WhyPayFromID = new string[]
                    {
                        "Preço da escola sem taxa de agência",
                        "Sem burocracia e com transparência",
                        "Assessoria e suporte fantástico",
                        "Online, fácil e com segurança"
                    },
                    WhyStudyAtThisSchool = new string[]
                    {
                        "Equipe altamente qualificada",
                        "Excelente localização",
                        "Infraestrutura completa",
                        "Salas de aula com ar condicionado",
                        "Free Wi-Fi",
                    },
                    Video = "https://www.youtube.com/embed/9kBnxnhLCSU"
                }
             );
        }
    }
}