using System;
using Xunit;

namespace Eng.Id.Challenge.Net.Test.School
{
    public class SchoolTest
    {
        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void DeveTestarNomeDaEscolaInvalida(string name)
        {
            Assert.Throws<ArgumentException>(() =>
                SchoolBuilder.New().WithName(name).Build());
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void DeveTestarEnderecoInvalido(string address)
        {
            Assert.Throws<ArgumentException>(() =>
                SchoolBuilder.New().WithAddress(address).Build());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DeveTestarMediaProSalaInvalido(int average)
        {
            Assert.Throws<ArgumentException>(() =>
                SchoolBuilder.New().WithAveragePerRoom(average).Build());
        }

        [Theory]
        [InlineData(1)]
        public void DeveTestarMediaProSalaValido(int average)
        {
            SchoolBuilder.New().WithAveragePerRoom(average).Build();
        }

        [Theory]
        [InlineData(29)]
        public void DeveTestarDuracaodaAulaInvalido(int temp)
        {
            Assert.Throws<ArgumentException>(() =>
                SchoolBuilder.New().WithClassDuration(temp).Build());
        }

        [Theory]
        [InlineData(30)]
        [InlineData(31)]
        public void DeveTestarDuracaodaAulaValido(int temp)
        {
            SchoolBuilder.New().WithClassDuration(temp).Build();
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void DeveTestarDescricaoInvalida(string desc)
        {
            Assert.Throws<ArgumentException>(() =>
                SchoolBuilder.New().WithDescription(desc).Build());
        }
    }
}