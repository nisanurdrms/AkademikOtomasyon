using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AkademikOtomasyon.Migrations
{
    /// <inheritdoc />
    public partial class OgrenciModelGuncelle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Ogrenciler",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "Bolum",
                table: "Ogrenciler");

            migrationBuilder.RenameColumn(
                name: "ogrNO",
                table: "Ogrenciler",
                newName: "OgrNo");

            migrationBuilder.RenameColumn(
                name: "Aktif",
                table: "Ogrenciler",
                newName: "Durum");

            migrationBuilder.AlterColumn<int>(
                name: "OgrNo",
                table: "Ogrenciler",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<int>(
                name: "id",
                table: "Ogrenciler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<int>(
                name: "Bolumid",
                table: "Ogrenciler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Resim",
                table: "Ogrenciler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ePosta",
                table: "Ogrenciler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ogrenciler",
                table: "Ogrenciler",
                column: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Ogrenciler",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "id",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "Bolumid",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "Resim",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "ePosta",
                table: "Ogrenciler");

            migrationBuilder.RenameColumn(
                name: "OgrNo",
                table: "Ogrenciler",
                newName: "ogrNO");

            migrationBuilder.RenameColumn(
                name: "Durum",
                table: "Ogrenciler",
                newName: "Aktif");

            migrationBuilder.AlterColumn<int>(
                name: "ogrNO",
                table: "Ogrenciler",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<string>(
                name: "Bolum",
                table: "Ogrenciler",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ogrenciler",
                table: "Ogrenciler",
                column: "ogrNO");
        }
    }
}
