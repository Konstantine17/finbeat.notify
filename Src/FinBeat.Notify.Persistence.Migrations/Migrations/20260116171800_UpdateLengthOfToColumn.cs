using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinBeat.Notify.Persistence.Migrations.Migrations
{

    public partial class UpdateLengthOfToColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "To",
                schema: "notify",
                table: "PushMessages",
                type: "character varying(525)",
                maxLength: 525,
                nullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "To",
                schema: "notify",
                table: "PushMessages",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false);
        }
    }
}
