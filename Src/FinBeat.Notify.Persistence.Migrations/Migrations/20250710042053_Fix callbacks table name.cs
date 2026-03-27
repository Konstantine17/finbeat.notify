using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinBeat.Notify.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class Fixcallbackstablename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CallbackEntity",
                schema: "notify",
                table: "CallbackEntity");

            migrationBuilder.RenameTable(
                name: "CallbackEntity",
                schema: "notify",
                newName: "WebhookCallbacks",
                newSchema: "notify");

            migrationBuilder.RenameIndex(
                name: "IX_CallbackEntity_ClientId",
                schema: "notify",
                table: "WebhookCallbacks",
                newName: "IX_WebhookCallbacks_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebhookCallbacks",
                schema: "notify",
                table: "WebhookCallbacks",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WebhookCallbacks",
                schema: "notify",
                table: "WebhookCallbacks");

            migrationBuilder.RenameTable(
                name: "WebhookCallbacks",
                schema: "notify",
                newName: "CallbackEntity",
                newSchema: "notify");

            migrationBuilder.RenameIndex(
                name: "IX_WebhookCallbacks_ClientId",
                schema: "notify",
                table: "CallbackEntity",
                newName: "IX_CallbackEntity_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CallbackEntity",
                schema: "notify",
                table: "CallbackEntity",
                column: "Id");
        }
    }
}
