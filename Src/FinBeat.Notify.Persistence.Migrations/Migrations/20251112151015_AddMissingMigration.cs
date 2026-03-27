using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinBeat.Notify.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExternalClientId",
                schema: "notify",
                table: "SmsMessages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalClientId",
                schema: "notify",
                table: "PushMessages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalClientId",
                schema: "notify",
                table: "MessageStatuses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalClientId",
                schema: "notify",
                table: "EmailMessages",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExternalClientId",
                schema: "notify",
                table: "SmsMessages");

            migrationBuilder.DropColumn(
                name: "ExternalClientId",
                schema: "notify",
                table: "PushMessages");

            migrationBuilder.DropColumn(
                name: "ExternalClientId",
                schema: "notify",
                table: "MessageStatuses");

            migrationBuilder.DropColumn(
                name: "ExternalClientId",
                schema: "notify",
                table: "EmailMessages");
        }
    }
}
