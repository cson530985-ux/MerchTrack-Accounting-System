using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MerchTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceCounter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InvoiceCounters",
                columns: table => new
                {
                    CounterDate = table.Column<DateTime>(type: "date", nullable: false),
                    LastNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceCounters", x => x.CounterDate);
                });

            var sp = @"CREATE PROCEDURE GetNextInvoiceNumber
    @date DATE,
    @NextVal INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    UPDATE InvoiceCounters SET LastNumber = LastNumber + 1 WHERE CounterDate = @date;
    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO InvoiceCounters (CounterDate, LastNumber) VALUES (@date, 1);
        SET @NextVal = 1;
    END
    ELSE
    BEGIN
        SELECT @NextVal = LastNumber FROM InvoiceCounters WHERE CounterDate = @date;
    END
    COMMIT TRANSACTION;
END";

            migrationBuilder.Sql(sp);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS GetNextInvoiceNumber;");

            migrationBuilder.DropTable(
                name: "InvoiceCounters");
        }
    }
}
