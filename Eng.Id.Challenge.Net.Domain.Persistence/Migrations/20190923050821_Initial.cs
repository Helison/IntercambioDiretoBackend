using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Eng.Id.Challenge.Net.Domain.Persistence.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Exchanges",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exchanges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    CountryId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Schools",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Category = table.Column<int>(nullable: false),
                    Address = table.Column<string>(nullable: true),
                    LogoUrl = table.Column<string>(nullable: true),
                    CityId = table.Column<int>(nullable: false),
                    PercenrageOfBrazilians = table.Column<double>(nullable: false),
                    AveragePerRoom = table.Column<int>(nullable: false),
                    ClassDuration = table.Column<TimeSpan>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    ImagesUrl = table.Column<string>(nullable: true),
                    WhyPayFromID = table.Column<string>(nullable: true),
                    WhyStudyAtThisSchool = table.Column<string>(nullable: true),
                    Video = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schools", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Schools_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "IsActive", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[] { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Malta", null, null });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "CountryId", "CreatedAt", "CreatedBy", "IsActive", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[] { 1, 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "St. Julians", null, null });

            migrationBuilder.InsertData(
                table: "Schools",
                columns: new[] { "Id", "Address", "AveragePerRoom", "Category", "CityId", "ClassDuration", "CreatedAt", "CreatedBy", "Description", "ImagesUrl", "IsActive", "LogoUrl", "Name", "PercenrageOfBrazilians", "UpdatedAt", "UpdatedBy", "Video", "WhyPayFromID", "WhyStudyAtThisSchool" },
                values: new object[] { 1, "Triq Alamein Road, Pembroke, PBK 1776 Malta", 10, 1, 1, new TimeSpan(0, 0, 45, 0, 0), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, @"A Sprachcaffe Malta te faz sentir em um verdadeiro clube de férias enquanto você estuda inglês numa ilha do Mediterrâneo!
Inaugurada em 1983 na cidade alemã de Frankfurt, a rede Sprachcaffe Language Plus ensina idiomas em 30 escolas espalhadas por 12 países ao redor do mundo. Cada localização foi escolhida não somente para o ensino da língua, mas também para promover ambientes descontraídos e estimulantes, nos quais o aluno aprende e se diverte com atividades culturais e de entretenimento.
Com mais de três décadas de atuação o grupo Sprachcaffe é credenciado por órgãos como: FIYTO, ALTO, FDSV, British Council e Instituto Cervantes da Espanha.
Situada em uma zona calma da Baía de St. Julians e a 10 minutos do pitoresco centro da cidade e do agitado bairro de Paceville, a Sprachcaffe apresenta uma infraestrutura completa em um prédio cuja arquitetura remete a uma fortaleza medieval.
As instalações incluem 23 salas de aula com ar condicionado, 6 salas de aulas externas, recepção 24 horas, salas de estudo, acesso Wi-Fi gratuito, salão de jogos, materiais pedagógicos à disposição do aluno, bar, restaurante, piscina, quadra de futebol, jardim, sala multimídia, biblioteca, refeitório, residência estudantil e terminal de ônibus a poucos metros da escola.
A equipe de funcionários é atenciosa e estão sempre prontos para atender a todas as necessidades do estudante. O corpo docente é composto por professores nativos, qualificados e certificados para ministrar aulas de inglês. As turmas são formadas por no máximo 10 pessoas e as aulas costumam ser dinâmicas, criativas e motivadoras.
Quer abrir novos horizontes, conhecer pessoas do mundo inteiro e destravar o inglês? Faça seu intercâmbio no exterior acontecer! Solicite seu orçamento ao lado para estudar na Sprachcaffe Malta sem taxa de agência com a IntercâmbioDireto.com, com suporte e assessoria grátis!", "http://www.intercambiodireto.com/image/Schools/0270/01.jpeg&http://www.intercambiodireto.com/image/Schools/0270/02.jpeg&http://www.intercambiodireto.com/image/Schools/0270/03.jpeg&http://www.intercambiodireto.com/image/Schools/0270/04.jpeg&http://www.intercambiodireto.com/image/Schools/0270/05.jpeg&http://www.intercambiodireto.com/image/Schools/0270/06.jpeg&http://www.intercambiodireto.com/image/Schools/0270/07.jpeg", true, "https://yt3.ggpht.com/a/AGF-l78S3i1Ux1eGG0z3tIbIxi7PysTue6Gd9T1TRA=s288-c-k-c0xffffffff-no-rj-mo", "Sprachcaffe Malta", 18.0, null, null, "https://www.youtube.com/embed/9kBnxnhLCSU", "Preço da escola sem taxa de agência&Sem burocracia e com transparência&Assessoria e suporte fantástico&Online, fácil e com segurança", "Equipe altamente qualificada&Excelente localização&Infraestrutura completa&Salas de aula com ar condicionado&Free Wi-Fi" });

            migrationBuilder.CreateIndex(
                name: "IX_Cities_CountryId",
                table: "Cities",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_CityId",
                table: "Schools",
                column: "CityId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Exchanges");

            migrationBuilder.DropTable(
                name: "Schools");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
