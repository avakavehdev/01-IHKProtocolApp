using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KVNO.ProtokollApp.DL.Database.Migrations
{
    /// <inheritdoc />
    public partial class CreateModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Locations",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Participants",
                schema: "dbo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Family = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participants", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Meetings",
                schema: "dbo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProtocolRegDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProtocolWriterID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeetingLeaderID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Topic = table.Column<string>(type: "nvarchar(201)", maxLength: 201, nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    LocationID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meetings", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Meetings_Locations_LocationID",
                        column: x => x.LocationID,
                        principalSchema: "dbo",
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeetingParticipantRelations",
                schema: "dbo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeetingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParticipantID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingParticipantRelations", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MeetingParticipantRelations_Meetings_MeetingID",
                        column: x => x.MeetingID,
                        principalSchema: "dbo",
                        principalTable: "Meetings",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MeetingParticipantRelations_Participants_ParticipantID",
                        column: x => x.ParticipantID,
                        principalSchema: "dbo",
                        principalTable: "Participants",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeetingTasks",
                schema: "dbo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", maxLength: 300, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MeetingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingTasks", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MeetingTasks_Meetings_MeetingID",
                        column: x => x.MeetingID,
                        principalSchema: "dbo",
                        principalTable: "Meetings",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MentionedItems",
                schema: "dbo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MeetingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MentionedItems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MentionedItems_Meetings_MeetingID",
                        column: x => x.MeetingID,
                        principalSchema: "dbo",
                        principalTable: "Meetings",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Problems",
                schema: "dbo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MeetingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Problems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Problems_Meetings_MeetingID",
                        column: x => x.MeetingID,
                        principalSchema: "dbo",
                        principalTable: "Meetings",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Meeting_Task_ParticipantRelations",
                schema: "dbo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeetingTaskID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParticipantID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meeting_Task_ParticipantRelations", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Meeting_Task_ParticipantRelations_MeetingTasks_MeetingTaskID",
                        column: x => x.MeetingTaskID,
                        principalSchema: "dbo",
                        principalTable: "MeetingTasks",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Meeting_Task_ParticipantRelations_Participants_ParticipantID",
                        column: x => x.ParticipantID,
                        principalSchema: "dbo",
                        principalTable: "Participants",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Meeting_Task_ParticipantRelations_MeetingTaskID",
                schema: "dbo",
                table: "Meeting_Task_ParticipantRelations",
                column: "MeetingTaskID");

            migrationBuilder.CreateIndex(
                name: "IX_Meeting_Task_ParticipantRelations_ParticipantID",
                schema: "dbo",
                table: "Meeting_Task_ParticipantRelations",
                column: "ParticipantID");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingParticipantRelations_MeetingID",
                schema: "dbo",
                table: "MeetingParticipantRelations",
                column: "MeetingID");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingParticipantRelations_ParticipantID",
                schema: "dbo",
                table: "MeetingParticipantRelations",
                column: "ParticipantID");

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_LocationID",
                schema: "dbo",
                table: "Meetings",
                column: "LocationID");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingTasks_MeetingID",
                schema: "dbo",
                table: "MeetingTasks",
                column: "MeetingID");

            migrationBuilder.CreateIndex(
                name: "IX_MentionedItems_MeetingID",
                schema: "dbo",
                table: "MentionedItems",
                column: "MeetingID");

            migrationBuilder.CreateIndex(
                name: "IX_Problems_MeetingID",
                schema: "dbo",
                table: "Problems",
                column: "MeetingID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Meeting_Task_ParticipantRelations",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MeetingParticipantRelations",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MentionedItems",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Problems",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MeetingTasks",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Participants",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Meetings",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Locations",
                schema: "dbo");
        }
    }
}
