using Microsoft.EntityFrameworkCore.Migrations;
                
                #nullable disable
                
namespace FinBeat.Notify.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddNormalizedTemplateId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "SmsTemplates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "SmsTemplateHistory",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "PushTemplates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "PushTemplateHistory",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "EmailTemplates",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "EmailTemplateHistory",
                type: "text",
                nullable: true);

            // backfill normalized values
            migrationBuilder.Sql("""
                                    UPDATE "notify"."SmsTemplates"
                                    SET "TemplateIdNormalized" = UPPER("TemplateId")
                                    WHERE "TemplateId" IS NOT NULL;
                                    
                                    UPDATE "notify"."SmsTemplateHistory"
                                    SET "TemplateIdNormalized" = UPPER("TemplateId")
                                    WHERE "TemplateId" IS NOT NULL;
                                    
                                    UPDATE "notify"."PushTemplates"
                                    SET "TemplateIdNormalized" = UPPER("TemplateId")
                                    WHERE "TemplateId" IS NOT NULL;
                                    
                                    UPDATE "notify"."PushTemplateHistory"
                                    SET "TemplateIdNormalized" = UPPER("TemplateId")
                                    WHERE "TemplateId" IS NOT NULL;
                                    
                                    UPDATE "notify"."EmailTemplates"
                                    SET "TemplateIdNormalized" = UPPER("TemplateId")
                                    WHERE "TemplateId" IS NOT NULL;
                                    
                                    UPDATE "notify"."EmailTemplateHistory"
                                    SET "TemplateIdNormalized" = UPPER("TemplateId")
                                    WHERE "TemplateId" IS NOT NULL;
                                """);

            // Make columns non-nullable after backfill
            migrationBuilder.AlterColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "SmsTemplates",
                type: "text",
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "SmsTemplateHistory",
                type: "text",
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "PushTemplates",
                type: "text",
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "PushTemplateHistory",
                type: "text",
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "EmailTemplates",
                type: "text",
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "EmailTemplateHistory",
                type: "text",
                nullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "SmsTemplates");

            migrationBuilder.DropColumn(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "SmsTemplateHistory");

            migrationBuilder.DropColumn(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "PushTemplates");

            migrationBuilder.DropColumn(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "PushTemplateHistory");

            migrationBuilder.DropColumn(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "EmailTemplates");

            migrationBuilder.DropColumn(
                name: "TemplateIdNormalized",
                schema: "notify",
                table: "EmailTemplateHistory");
        }
    }
}
