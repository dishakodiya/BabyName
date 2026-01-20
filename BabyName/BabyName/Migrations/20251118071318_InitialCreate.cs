using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BabyName.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Created = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Modified = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__1788CCACAFDC4EE5", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    Created = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Modified = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Categori__19093A2B9FF5E94C", x => x.CategoryID);
                    table.ForeignKey(
                        name: "FK__Categorie__UserI__71D1E811",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Religions",
                columns: table => new
                {
                    ReligionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReligionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    Created = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Modified = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Religion__D3ADAB4A9AF91873", x => x.ReligionID);
                    table.ForeignKey(
                        name: "FK__Religions__UserI__75A278F5",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "ZodiacSigns",
                columns: table => new
                {
                    ZodiacSignID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Element = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ImageURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    Created = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Modified = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ZodiacSi__484241221A57FDF3", x => x.ZodiacSignID);
                    table.ForeignKey(
                        name: "FK__ZodiacSig__UserI__0A9D95DB",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "BabyNames",
                columns: table => new
                {
                    NameID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Meaning = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReligionID = table.Column<int>(type: "int", nullable: true),
                    GenderName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CategoryID = table.Column<int>(type: "int", nullable: true),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    Created = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Modified = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__BabyName__EE1C17C1713DAFD2", x => x.NameID);
                    table.ForeignKey(
                        name: "FK__BabyNames__Categ__7A672E12",
                        column: x => x.CategoryID,
                        principalTable: "Categories",
                        principalColumn: "CategoryID");
                    table.ForeignKey(
                        name: "FK__BabyNames__Relig__797309D9",
                        column: x => x.ReligionID,
                        principalTable: "Religions",
                        principalColumn: "ReligionID");
                    table.ForeignKey(
                        name: "FK__BabyNames__UserI__7B5B524B",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "CategorieWeisNames",
                columns: table => new
                {
                    CategorieWeisNamesID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameID = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CategoryID = table.Column<int>(type: "int", nullable: true),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    Created = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Modified = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Categori__41F28B38270803B9", x => x.CategorieWeisNamesID);
                    table.ForeignKey(
                        name: "FK__Categorie__Categ__00200768",
                        column: x => x.CategoryID,
                        principalTable: "Categories",
                        principalColumn: "CategoryID");
                    table.ForeignKey(
                        name: "FK__Categorie__NameI__7F2BE32F",
                        column: x => x.NameID,
                        principalTable: "BabyNames",
                        principalColumn: "NameID");
                    table.ForeignKey(
                        name: "FK__Categorie__UserI__01142BA1",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "FavoriteBabyNames",
                columns: table => new
                {
                    FavoriteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    NameID = table.Column<int>(type: "int", nullable: false),
                    Created = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Modified = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Favorite__CE74FAF5FA9EF74A", x => x.FavoriteID);
                    table.ForeignKey(
                        name: "FK__FavoriteB__NameI__0F624AF8",
                        column: x => x.NameID,
                        principalTable: "BabyNames",
                        principalColumn: "NameID");
                    table.ForeignKey(
                        name: "FK__FavoriteB__UserI__0E6E26BF",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "ReligionsWeisNames",
                columns: table => new
                {
                    ReligionsWeisNamesID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameID = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Religion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReligionID = table.Column<int>(type: "int", nullable: true),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    Created = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Modified = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Religion__A5AAE7CA7446C831", x => x.ReligionsWeisNamesID);
                    table.ForeignKey(
                        name: "FK__Religions__NameI__04E4BC85",
                        column: x => x.NameID,
                        principalTable: "BabyNames",
                        principalColumn: "NameID");
                    table.ForeignKey(
                        name: "FK__Religions__Relig__05D8E0BE",
                        column: x => x.ReligionID,
                        principalTable: "Religions",
                        principalColumn: "ReligionID");
                    table.ForeignKey(
                        name: "FK__Religions__UserI__06CD04F7",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BabyNames_CategoryID",
                table: "BabyNames",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_BabyNames_ReligionID",
                table: "BabyNames",
                column: "ReligionID");

            migrationBuilder.CreateIndex(
                name: "IX_BabyNames_UserID",
                table: "BabyNames",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_UserID",
                table: "Categories",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_CategorieWeisNames_CategoryID",
                table: "CategorieWeisNames",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_CategorieWeisNames_NameID",
                table: "CategorieWeisNames",
                column: "NameID");

            migrationBuilder.CreateIndex(
                name: "IX_CategorieWeisNames_UserID",
                table: "CategorieWeisNames",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteBabyNames_NameID",
                table: "FavoriteBabyNames",
                column: "NameID");

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteBabyNames_UserID",
                table: "FavoriteBabyNames",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Religions_UserID",
                table: "Religions",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_ReligionsWeisNames_NameID",
                table: "ReligionsWeisNames",
                column: "NameID");

            migrationBuilder.CreateIndex(
                name: "IX_ReligionsWeisNames_ReligionID",
                table: "ReligionsWeisNames",
                column: "ReligionID");

            migrationBuilder.CreateIndex(
                name: "IX_ReligionsWeisNames_UserID",
                table: "ReligionsWeisNames",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_ZodiacSigns_UserID",
                table: "ZodiacSigns",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CategorieWeisNames");

            migrationBuilder.DropTable(
                name: "FavoriteBabyNames");

            migrationBuilder.DropTable(
                name: "ReligionsWeisNames");

            migrationBuilder.DropTable(
                name: "ZodiacSigns");

            migrationBuilder.DropTable(
                name: "BabyNames");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Religions");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
