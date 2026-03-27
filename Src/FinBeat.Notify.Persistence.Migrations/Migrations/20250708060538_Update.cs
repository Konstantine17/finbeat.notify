using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinBeat.Notify.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class Update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Message",
                schema: "notify",
                table: "SmsTemplates",
                newName: "Text");

            migrationBuilder.RenameColumn(
                name: "Message",
                schema: "notify",
                table: "SmsTemplateHistory",
                newName: "Text");

            migrationBuilder.RenameColumn(
                name: "Message",
                schema: "notify",
                table: "PushTemplates",
                newName: "Text");

            migrationBuilder.RenameColumn(
                name: "Message",
                schema: "notify",
                table: "PushTemplateHistory",
                newName: "Text");

            migrationBuilder.RenameColumn(
                name: "Body",
                schema: "notify",
                table: "EmailTemplates",
                newName: "Text");

            migrationBuilder.RenameColumn(
                name: "Body",
                schema: "notify",
                table: "EmailTemplateHistory",
                newName: "Text");

            migrationBuilder.AddColumn<string>(
                name: "From",
                schema: "notify",
                table: "SmsTemplates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "From",
                schema: "notify",
                table: "SmsTemplateHistory",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "From",
                schema: "notify",
                table: "PushTemplates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "From",
                schema: "notify",
                table: "PushTemplateHistory",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PushMessages",
                schema: "notify",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    From = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    To = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Reference = table.Column<string>(type: "text", nullable: true),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: true),
                    Message = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PushMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SmsMessages",
                schema: "notify",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    From = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    To = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Reference = table.Column<string>(type: "text", nullable: true),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: true),
                    Message = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmsMessages", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PushMessages",
                schema: "notify");

            migrationBuilder.DropTable(
                name: "SmsMessages",
                schema: "notify");

            migrationBuilder.DropColumn(
                name: "From",
                schema: "notify",
                table: "SmsTemplates");

            migrationBuilder.DropColumn(
                name: "From",
                schema: "notify",
                table: "SmsTemplateHistory");

            migrationBuilder.DropColumn(
                name: "From",
                schema: "notify",
                table: "PushTemplates");

            migrationBuilder.DropColumn(
                name: "From",
                schema: "notify",
                table: "PushTemplateHistory");

            migrationBuilder.RenameColumn(
                name: "Text",
                schema: "notify",
                table: "SmsTemplates",
                newName: "Message");

            migrationBuilder.RenameColumn(
                name: "Text",
                schema: "notify",
                table: "SmsTemplateHistory",
                newName: "Message");

            migrationBuilder.RenameColumn(
                name: "Text",
                schema: "notify",
                table: "PushTemplates",
                newName: "Message");

            migrationBuilder.RenameColumn(
                name: "Text",
                schema: "notify",
                table: "PushTemplateHistory",
                newName: "Message");

            migrationBuilder.RenameColumn(
                name: "Text",
                schema: "notify",
                table: "EmailTemplates",
                newName: "Body");

            migrationBuilder.RenameColumn(
                name: "Text",
                schema: "notify",
                table: "EmailTemplateHistory",
                newName: "Body");
        }
    }
}
