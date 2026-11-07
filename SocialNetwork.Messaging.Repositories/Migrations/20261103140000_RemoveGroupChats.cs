using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SocialNetwork.Messaging.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class RemoveGroupChats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DELETE m FROM [Message] AS m INNER JOIN [Conversation] AS c ON c.[Id] = m.[ConversationId] WHERE c.[Type] = 1;");

            migrationBuilder.DropTable(
                name: "ConversationMember");

            migrationBuilder.Sql("DELETE FROM [Conversation] WHERE [Type] = 1;");

            migrationBuilder.DropIndex(
                name: "IX_Conversation_PrivateUserHigh",
                table: "Conversation");

            migrationBuilder.DropIndex(
                name: "UX_Conversation_PrivatePair",
                table: "Conversation");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Conversation_MemberCount",
                table: "Conversation");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Conversation_NameLength",
                table: "Conversation");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Conversation_Shape",
                table: "Conversation");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Conversation_Type",
                table: "Conversation");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "Conversation");

            migrationBuilder.DropColumn(
                name: "IsClosed",
                table: "Conversation");

            migrationBuilder.DropColumn(
                name: "MemberCount",
                table: "Conversation");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Conversation");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Conversation");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Conversation");

            migrationBuilder.AlterColumn<Guid>(
                name: "PrivateUserLowId",
                table: "Conversation",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PrivateUserHighId",
                table: "Conversation",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_PrivateUserHigh",
                table: "Conversation",
                column: "PrivateUserHighId");

            migrationBuilder.CreateIndex(
                name: "UX_Conversation_PrivatePair",
                table: "Conversation",
                columns: new[] { "PrivateUserLowId", "PrivateUserHighId" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Conversation_PrivatePair",
                table: "Conversation",
                sql: "[PrivateUserLowId] < [PrivateUserHighId]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Conversation_PrivatePair",
                table: "Conversation");

            migrationBuilder.DropIndex(
                name: "IX_Conversation_PrivateUserHigh",
                table: "Conversation");

            migrationBuilder.DropIndex(
                name: "UX_Conversation_PrivatePair",
                table: "Conversation");

            migrationBuilder.AlterColumn<Guid>(
                name: "PrivateUserLowId",
                table: "Conversation",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "PrivateUserHighId",
                table: "Conversation",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "Conversation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsClosed",
                table: "Conversation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MemberCount",
                table: "Conversation",
                type: "int",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Conversation",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Conversation",
                type: "rowversion",
                rowVersion: true,
                nullable: false);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                table: "Conversation",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateTable(
                name: "ConversationMember",
                columns: table => new
                {
                    ConversationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationMember", x => new { x.ConversationId, x.UserId });
                    table.ForeignKey(
                        name: "FK_ConversationMember_Conversation_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationMember_User",
                table: "ConversationMember",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_PrivateUserHigh",
                table: "Conversation",
                column: "PrivateUserHighId",
                filter: "[Type] = 0");

            migrationBuilder.CreateIndex(
                name: "UX_Conversation_PrivatePair",
                table: "Conversation",
                columns: new[] { "PrivateUserLowId", "PrivateUserHighId" },
                unique: true,
                filter: "[Type] = 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Conversation_MemberCount",
                table: "Conversation",
                sql: "[MemberCount] >= 0 AND [MemberCount] <= 20");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Conversation_NameLength",
                table: "Conversation",
                sql: "[Name] IS NULL OR LEN([Name]) >= 3");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Conversation_Shape",
                table: "Conversation",
                sql: "([Type] = 1 AND [Name] IS NOT NULL AND [CreatorId] IS NOT NULL AND [PrivateUserLowId] IS NULL AND [PrivateUserHighId] IS NULL) OR ([Type] = 0 AND [Name] IS NULL AND [PrivateUserLowId] IS NOT NULL AND [PrivateUserHighId] IS NOT NULL AND [PrivateUserLowId] < [PrivateUserHighId])");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Conversation_Type",
                table: "Conversation",
                sql: "[Type] IN (0, 1)");
        }
    }
}
