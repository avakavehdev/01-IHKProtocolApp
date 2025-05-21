using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KVNO.ProtokollApp.DL.Database.Migrations
{
    /// <inheritdoc />
    public partial class MeetingLeaderAndProtocolWriterRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Meetings_MeetingLeaderID",
                schema: "dbo",
                table: "Meetings",
                column: "MeetingLeaderID");

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_ProtocolWriterID",
                schema: "dbo",
                table: "Meetings",
                column: "ProtocolWriterID");

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_Participants_MeetingLeaderID",
                schema: "dbo",
                table: "Meetings",
                column: "MeetingLeaderID",
                principalSchema: "dbo",
                principalTable: "Participants",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_Participants_ProtocolWriterID",
                schema: "dbo",
                table: "Meetings",
                column: "ProtocolWriterID",
                principalSchema: "dbo",
                principalTable: "Participants",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_Participants_MeetingLeaderID",
                schema: "dbo",
                table: "Meetings");

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_Participants_ProtocolWriterID",
                schema: "dbo",
                table: "Meetings");

            migrationBuilder.DropIndex(
                name: "IX_Meetings_MeetingLeaderID",
                schema: "dbo",
                table: "Meetings");

            migrationBuilder.DropIndex(
                name: "IX_Meetings_ProtocolWriterID",
                schema: "dbo",
                table: "Meetings");
        }
    }
}
