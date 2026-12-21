using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalManagement.Dados.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ESPECIALIDADES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nome = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ESPECIALIDADES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PACIENTES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nome = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    Cpf = table.Column<string>(type: "NVARCHAR2(11)", maxLength: 11, nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    Telefone = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PACIENTES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PROFISSIONAIS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nome = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    RegistroProfissional = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false),
                    EspecialidadeId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PROFISSIONAIS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PROFISSIONAIS_ESPECIALIDADES_EspecialidadeId",
                        column: x => x.EspecialidadeId,
                        principalTable: "ESPECIALIDADES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CONSULTAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    PacienteId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ProfissionalId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DataHora = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    Status = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONSULTAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CONSULTAS_PACIENTES_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "PACIENTES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CONSULTAS_PROFISSIONAIS_ProfissionalId",
                        column: x => x.ProfissionalId,
                        principalTable: "PROFISSIONAIS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ATENDIMENTOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ConsultaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DataRealizacao = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    Descricao = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Observacoes = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ATENDIMENTOS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ATENDIMENTOS_CONSULTAS_ConsultaId",
                        column: x => x.ConsultaId,
                        principalTable: "CONSULTAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ATENDIMENTOS_ConsultaId",
                table: "ATENDIMENTOS",
                column: "ConsultaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CONSULTAS_PacienteId",
                table: "CONSULTAS",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_CONSULTAS_ProfissionalId_DataHora",
                table: "CONSULTAS",
                columns: new[] { "ProfissionalId", "DataHora" });

            migrationBuilder.CreateIndex(
                name: "IX_ESPECIALIDADES_Nome",
                table: "ESPECIALIDADES",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PACIENTES_Cpf",
                table: "PACIENTES",
                column: "Cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PROFISSIONAIS_EspecialidadeId",
                table: "PROFISSIONAIS",
                column: "EspecialidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_PROFISSIONAIS_RegistroProfissional",
                table: "PROFISSIONAIS",
                column: "RegistroProfissional",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ATENDIMENTOS");

            migrationBuilder.DropTable(
                name: "CONSULTAS");

            migrationBuilder.DropTable(
                name: "PACIENTES");

            migrationBuilder.DropTable(
                name: "PROFISSIONAIS");

            migrationBuilder.DropTable(
                name: "ESPECIALIDADES");
        }
    }
}
