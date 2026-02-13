using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WeltRettung.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aggressors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Vorname = table.Column<string>(type: "TEXT", nullable: false),
                    Nachname = table.Column<string>(type: "TEXT", nullable: false),
                    Spezialgebiet = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aggressors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Helds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Beruf = table.Column<string>(type: "TEXT", nullable: false),
                    Vorname = table.Column<string>(type: "TEXT", nullable: false),
                    Nachname = table.Column<string>(type: "TEXT", nullable: false),
                    EMail = table.Column<string>(type: "TEXT", nullable: false),
                    über18 = table.Column<bool>(type: "INTEGER", nullable: false),
                    HeldenStärke = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Helds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bedrohungs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Bedrohungsname = table.Column<string>(type: "TEXT", nullable: false),
                    BedrohungReal = table.Column<bool>(type: "INTEGER", nullable: false),
                    Bedrohungsgrad = table.Column<int>(type: "INTEGER", nullable: false),
                    AggressorId = table.Column<int>(type: "INTEGER", nullable: false),
                    HeldId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bedrohungs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bedrohungs_Aggressors_AggressorId",
                        column: x => x.AggressorId,
                        principalTable: "Aggressors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bedrohungs_Helds_HeldId",
                        column: x => x.HeldId,
                        principalTable: "Helds",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bedrohungs_AggressorId",
                table: "Bedrohungs",
                column: "AggressorId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bedrohungs_HeldId",
                table: "Bedrohungs",
                column: "HeldId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bedrohungs");

            migrationBuilder.DropTable(
                name: "Aggressors");

            migrationBuilder.DropTable(
                name: "Helds");
        }
    }
}
