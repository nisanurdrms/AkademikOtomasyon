using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AkademikOtomasyon.Migrations
{
    /// <inheritdoc />
    public partial class DersOgretmenIDEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OgretmenID",
                table: "Dersler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OgretmenID",
                table: "Dersler");
        }
    }
}
