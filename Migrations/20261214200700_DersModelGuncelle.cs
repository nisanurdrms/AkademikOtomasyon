using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AkademikOtomasyon.Migrations
{
    /// <inheritdoc />
    public partial class DersModelGuncelle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DersTuru",
                table: "Dersler");

            migrationBuilder.RenameColumn(
                name: "SinifDuzeyi",
                table: "Dersler",
                newName: "Sinif");

            migrationBuilder.RenameColumn(
                name: "OgretimGorevlisi",
                table: "Dersler",
                newName: "Durum");

            migrationBuilder.RenameColumn(
                name: "DersID",
                table: "Dersler",
                newName: "id");

            migrationBuilder.AddColumn<int>(
                name: "ACTS",
                table: "Dersler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Bolumid",
                table: "Dersler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ACTS",
                table: "Dersler");

            migrationBuilder.DropColumn(
                name: "Bolumid",
                table: "Dersler");

            migrationBuilder.RenameColumn(
                name: "Sinif",
                table: "Dersler",
                newName: "SinifDuzeyi");

            migrationBuilder.RenameColumn(
                name: "Durum",
                table: "Dersler",
                newName: "OgretimGorevlisi");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Dersler",
                newName: "DersID");

            migrationBuilder.AddColumn<string>(
                name: "DersTuru",
                table: "Dersler",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
