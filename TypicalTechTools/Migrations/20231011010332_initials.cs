using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TypicalTechTools.Migrations
{
    /// <inheritdoc />
    public partial class initials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    CommentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommentText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.CommentId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductCode = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProductPrice = table.Column<double>(type: "float", nullable: false),
                    ProductDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AdminUsers",
                columns: new[] { "Id", "PasswordHash", "UserName" },
                values: new object[,]
                {
                    { 1, "$2a$11$mkre.hQsCHxV1iTaGXF0POjmgFPU7nW0hlcPALAwc4mPEMt84w0re", "Admin" },
                    { 2, "$2a$11$JCSA6qSeRn9KB9TI/1HNK.lQ1K7Z6Q.TMjYES5kNTURlGGJSv42m6", "Glenda" }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "CommentId", "CommentText", "ProductCode" },
                values: new object[,]
                {
                    { 1, "This is a great product. Highly Recommended.", 12345 },
                    { 2, "Not worth the excessive price. Stick with a cheaper generic one.", 12350 },
                    { 3, "A great budget buy. As good as some of the expensive alternatives.", 12345 },
                    { 4, "Total garbage. Never buying this brand again.", 12347 },
                    { 5, "Wonderful product. Amazing!", 12345 },
                    { 6, "Too pricey. Can get more cheaper than this. Ridiculous.", 12345 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "ProductCode", "ProductDescription", "ProductName", "ProductPrice" },
                values: new object[,]
                {
                    { 1, 12345, "bluetooth headphones with fair battery life and 1 month warranty", "Generic Headphones", 84.989999999999995 },
                    { 2, 12346, "bluetooth headphones with good battery life and 6 month warranty", "Expensive Headphones", 149.99000000000001 },
                    { 3, 12347, "bluetooth headphones with good battery life and 12 month warranty", "Name Brand Headphones", 199.99000000000001 },
                    { 4, 12348, "simple bluetooth pointing device", "Generic Wireless Mouse", 39.990000000000002 },
                    { 5, 12349, "mouse and keyboard wired combination", "Logitach Mouse and Keyboard", 73.989999999999995 },
                    { 6, 12350, "quality wireless mouse", "Logoitach Wireless Mouse", 149.99000000000001 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminUsers");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
