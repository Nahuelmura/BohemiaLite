using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoBohemia.Migrations
{
    /// <inheritdoc />
    public partial class ComposicionPersonaEmpleadoCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Personas",
                type: "TEXT",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "_TempClienteID",
                table: "Personas",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PersonaID",
                table: "Clientes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Empleados",
                columns: table => new
                {
                    EmpleadoID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PersonaID = table.Column<int>(type: "INTEGER", nullable: false),
                    IdentityUserId = table.Column<string>(type: "TEXT", nullable: true),
                    Roll = table.Column<int>(type: "INTEGER", nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    LocalID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empleados", x => x.EmpleadoID);
                    table.ForeignKey(
                        name: "FK_Empleados_Locales_LocalID",
                        column: x => x.LocalID,
                        principalTable: "Locales",
                        principalColumn: "LocalID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Empleados_Personas_PersonaID",
                        column: x => x.PersonaID,
                        principalTable: "Personas",
                        principalColumn: "PersonaID",
                        onDelete: ReferentialAction.Restrict);
                });

            // Migrar datos existentes de Personas -> Empleados
            migrationBuilder.Sql(@"
                UPDATE Personas SET Email = Mail WHERE Mail IS NOT NULL;
                INSERT INTO Empleados (PersonaID, IdentityUserId, Roll, Activo, LocalID)
                SELECT PersonaID, IdentityUserId, Roll, Activo, LocalID
                FROM Personas
                WHERE IdentityUserId IS NOT NULL;
            ");

            // Migrar datos existentes de Clientes -> Personas y enlazar PersonaID
            migrationBuilder.Sql(@"
                INSERT INTO Personas (Nombre, Apellido, Telefono, Domicilio, Localidad, Dni, Email, LocalID, _TempClienteID, Roll, Activo)
                SELECT Nombre, Apellido, Telefono, Domicilio, Localidad, Dni_cuil, Email, LocalID, ClienteID, 0, 1
                FROM Clientes;

                UPDATE Clientes
                SET PersonaID = (
                    SELECT PersonaID FROM Personas WHERE Personas._TempClienteID = Clientes.ClienteID
                );
            ");

            migrationBuilder.DropColumn(
                name: "_TempClienteID",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Mail",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Roll",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Apellido",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Dni_cuil",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Domicilio",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Localidad",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Telefono",
                table: "Clientes");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_PersonaID",
                table: "Clientes",
                column: "PersonaID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_LocalID",
                table: "Empleados",
                column: "LocalID");

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_PersonaID",
                table: "Empleados",
                column: "PersonaID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Personas_PersonaID",
                table: "Clientes",
                column: "PersonaID",
                principalTable: "Personas",
                principalColumn: "PersonaID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Personas_PersonaID",
                table: "Clientes");

            migrationBuilder.DropTable(
                name: "Empleados");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_PersonaID",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PersonaID",
                table: "Clientes");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Personas",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "Personas",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mail",
                table: "Personas",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Roll",
                table: "Personas",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Apellido",
                table: "Clientes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Dni_cuil",
                table: "Clientes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Domicilio",
                table: "Clientes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Clientes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Localidad",
                table: "Clientes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Clientes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telefono",
                table: "Clientes",
                type: "TEXT",
                nullable: true);
        }
    }
}
