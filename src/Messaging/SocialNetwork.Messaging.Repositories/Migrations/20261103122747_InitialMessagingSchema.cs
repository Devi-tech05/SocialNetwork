using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SocialNetwork.Messaging.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class InitialMessagingSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Conversation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    PrivateUserLowId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PrivateUserHighId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MemberCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversation", x => x.Id);
                    table.CheckConstraint("CK_Conversation_MemberCount", "[MemberCount] >= 0 AND [MemberCount] <= 20");
                    table.CheckConstraint("CK_Conversation_NameLength", "[Name] IS NULL OR LEN([Name]) >= 3");
                    table.CheckConstraint("CK_Conversation_Shape", "([Type] = 1 AND [Name] IS NOT NULL AND [CreatorId] IS NOT NULL AND [PrivateUserLowId] IS NULL AND [PrivateUserHighId] IS NULL) OR ([Type] = 0 AND [Name] IS NULL AND [PrivateUserLowId] IS NOT NULL AND [PrivateUserHighId] IS NOT NULL AND [PrivateUserLowId] < [PrivateUserHighId])");
                    table.CheckConstraint("CK_Conversation_Type", "[Type] IN (0, 1)");
                });

            migrationBuilder.CreateTable(
                name: "FriendPairReplica",
                columns: table => new
                {
                    UserLowId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserHighId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FriendPairReplica", x => new { x.UserLowId, x.UserHighId });
                    table.CheckConstraint("CK_FriendPairReplica_Order", "[UserLowId] < [UserHighId]");
                });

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

            migrationBuilder.CreateTable(
                name: "Message",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SenderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Message", x => x.Id);
                    table.CheckConstraint("CK_Message_TextNotEmpty", "LEN([Text]) > 0");
                    table.ForeignKey(
                        name: "FK_Message_Conversation_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_ConversationMember_User",
                table: "ConversationMember",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FriendPairReplica_High",
                table: "FriendPairReplica",
                column: "UserHighId");

            migrationBuilder.CreateIndex(
                name: "IX_Message_History",
                table: "Message",
                columns: new[] { "ConversationId", "CreatedAt", "Id" },
                descending: new[] { false, true, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConversationMember");

            migrationBuilder.DropTable(
                name: "FriendPairReplica");

            migrationBuilder.DropTable(
                name: "Message");

            migrationBuilder.DropTable(
                name: "Conversation");
        }
    }
}
