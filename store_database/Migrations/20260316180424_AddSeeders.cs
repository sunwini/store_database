using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace store_database.Migrations
{
    /// <inheritdoc />
    public partial class AddSeeders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "ID", "NAME" },
                values: new object[,]
                {
                    { 1, "Bakery" },
                    { 2, "Fresh produce" },
                    { 3, "Dairy" }
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "ID", "NAME" },
                values: new object[,]
                {
                    { 1, "Ukraine" },
                    { 2, "Poland" },
                    { 3, "Germany" }
                });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "ID", "NAME" },
                values: new object[,]
                {
                    { 1, "Manager" },
                    { 2, "Crew member" },
                    { 3, "Instructor" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "ID", "CountryID", "NAME" },
                values: new object[,]
                {
                    { 1, 1, "Ternopil" },
                    { 2, 2, "Warsaw" },
                    { 3, 3, "Rostock" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ID", "CategoryID", "DISCOUNT", "IS_IN_STOCK", "NAME", "PRICE", "QUANTITY" },
                values: new object[,]
                {
                    { 1, 2, 0f, true, "Banana", 10m, 10 },
                    { 2, 3, 5f, true, "Yoghurt", 25m, 30 },
                    { 3, 1, 0f, false, "Bread", 15m, 0 }
                });

            migrationBuilder.InsertData(
                table: "Stores",
                columns: new[] { "ID", "ADDRESS", "CityID", "NAME", "PARKING_AREA" },
                values: new object[,]
                {
                    { 1, "L'vivs'ka 2", 1, "Simi", 5 },
                    { 2, "Komitetu Obrony Robotnikow 45", 2, "Zhabka", 2 },
                    { 3, "Doberaner 144", 3, "LIDL", 3 }
                });

            migrationBuilder.InsertData(
                table: "Workers",
                columns: new[] { "ID", "EMAIL", "FIRST_NAME", "LAST_NAME", "PHONE_NUMBER", "PositionID", "SALARY", "StoreID" },
                values: new object[,]
                {
                    { 1, "oksanatkachuk@gmail.com", "Oksana", "Tkachuk", "+380974563212", 2, 18000m, 1 },
                    { 2, "nowakmaria@gmail.com", "Maria", "Nowak", "+48567983021", 3, 20000m, 2 },
                    { 3, "weberleo@gmail.com", "Leonie", "Weber", "+493012763492", 1, 24000m, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Workers",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Workers",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Workers",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Positions",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Positions",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Positions",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Stores",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Stores",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Stores",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "ID",
                keyValue: 3);
        }
    }
}
