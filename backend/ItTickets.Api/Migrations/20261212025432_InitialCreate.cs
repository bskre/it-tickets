using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ItTickets.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sla_rules",
                columns: table => new
                {
                    priority = table.Column<string>(type: "TEXT", nullable: false),
                    response_ms = table.Column<long>(type: "INTEGER", nullable: false),
                    resolution_ms = table.Column<long>(type: "INTEGER", nullable: false),
                    mode = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sla_rules", x => x.priority);
                    table.CheckConstraint("CK_sla_rules_mode", "mode IN ('8x5', '24x7')");
                    table.CheckConstraint("CK_sla_rules_priority", "priority IN ('Критический', 'Высокий', 'Средний', 'Низкий')");
                    table.CheckConstraint("CK_sla_rules_resolution_ms", "resolution_ms >= 0");
                    table.CheckConstraint("CK_sla_rules_response_ms", "response_ms >= 0");
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<string>(type: "TEXT", nullable: false),
                    name = table.Column<string>(type: "TEXT", nullable: false),
                    role = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.CheckConstraint("CK_users_role", "role IN ('Заявитель', 'Исполнитель', 'Руководитель', 'Администратор')");
                });

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", nullable: false),
                    default_assignee_id = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.id);
                    table.ForeignKey(
                        name: "FK_categories_users_default_assignee_id",
                        column: x => x.default_assignee_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    type = table.Column<string>(type: "TEXT", nullable: false),
                    subject = table.Column<string>(type: "TEXT", nullable: false),
                    description = table.Column<string>(type: "TEXT", nullable: false),
                    priority = table.Column<string>(type: "TEXT", nullable: false),
                    category_id = table.Column<int>(type: "INTEGER", nullable: false),
                    author_id = table.Column<string>(type: "TEXT", nullable: false),
                    assignee_id = table.Column<string>(type: "TEXT", nullable: true),
                    status = table.Column<string>(type: "TEXT", nullable: false),
                    created = table.Column<long>(type: "INTEGER", nullable: false),
                    first_at = table.Column<long>(type: "INTEGER", nullable: true),
                    resolved_at = table.Column<long>(type: "INTEGER", nullable: true),
                    paused_at = table.Column<long>(type: "INTEGER", nullable: true),
                    paused_total = table.Column<long>(type: "INTEGER", nullable: false, defaultValue: 0L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tickets", x => x.id);
                    table.CheckConstraint("CK_tickets_paused_total", "paused_total >= 0");
                    table.CheckConstraint("CK_tickets_status", "status IN ('Новая', 'В работе', 'Ожидание', 'Решена', 'Закрыта')");
                    table.CheckConstraint("CK_tickets_type", "type IN ('Инцидент', 'Запрос на обслуживание')");
                    table.ForeignKey(
                        name: "FK_tickets_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_sla_rules_priority",
                        column: x => x.priority,
                        principalTable: "sla_rules",
                        principalColumn: "priority",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_users_assignee_id",
                        column: x => x.assignee_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tickets_users_author_id",
                        column: x => x.author_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_categories",
                columns: table => new
                {
                    user_id = table.Column<string>(type: "TEXT", nullable: false),
                    category_id = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_categories", x => new { x.user_id, x.category_id });
                    table.ForeignKey(
                        name: "FK_user_categories_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_categories_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ticket_comments",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ticket_id = table.Column<int>(type: "INTEGER", nullable: false),
                    author_id = table.Column<string>(type: "TEXT", nullable: false),
                    text = table.Column<string>(type: "TEXT", nullable: false),
                    created = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_comments", x => x.id);
                    table.ForeignKey(
                        name: "FK_ticket_comments_tickets_ticket_id",
                        column: x => x.ticket_id,
                        principalTable: "tickets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ticket_comments_users_author_id",
                        column: x => x.author_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ticket_history",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ticket_id = table.Column<int>(type: "INTEGER", nullable: false),
                    user_id = table.Column<string>(type: "TEXT", nullable: false),
                    action = table.Column<string>(type: "TEXT", nullable: false),
                    created = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_history", x => x.id);
                    table.ForeignKey(
                        name: "FK_ticket_history_tickets_ticket_id",
                        column: x => x.ticket_id,
                        principalTable: "tickets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ticket_history_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "sla_rules",
                columns: new[] { "priority", "mode", "resolution_ms", "response_ms" },
                values: new object[,]
                {
                    { "Высокий", "24x7", 28800000L, 7200000L },
                    { "Критический", "24x7", 14400000L, 3600000L },
                    { "Низкий", "8x5", 144000000L, 28800000L },
                    { "Средний", "8x5", 57600000L, 14400000L }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "name", "role" },
                values: new object[,]
                {
                    { "u1", "Анна Орлова", "Заявитель" },
                    { "u2", "Игорь Власов", "Исполнитель" },
                    { "u3", "Мария Седова", "Исполнитель" },
                    { "u4", "Павел Громов", "Руководитель" },
                    { "u5", "Администратор", "Администратор" }
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "id", "default_assignee_id", "name" },
                values: new object[,]
                {
                    { 1, "u2", "Сеть и VPN" },
                    { 2, "u2", "Оборудование" },
                    { 3, "u3", "Программы" },
                    { 4, "u3", "Доступы и учётки" }
                });

            migrationBuilder.InsertData(
                table: "user_categories",
                columns: new[] { "category_id", "user_id" },
                values: new object[,]
                {
                    { 1, "u2" },
                    { 2, "u2" },
                    { 3, "u3" },
                    { 4, "u3" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_categories_default_assignee_id",
                table: "categories",
                column: "default_assignee_id");

            migrationBuilder.CreateIndex(
                name: "IX_categories_name",
                table: "categories",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_comments_author_id",
                table: "ticket_comments",
                column: "author_id");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_comments_ticket_id_created",
                table: "ticket_comments",
                columns: new[] { "ticket_id", "created" });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_history_ticket_id_created",
                table: "ticket_history",
                columns: new[] { "ticket_id", "created" });

            migrationBuilder.CreateIndex(
                name: "IX_ticket_history_user_id",
                table: "ticket_history",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_assignee_id_status",
                table: "tickets",
                columns: new[] { "assignee_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_tickets_author_id_created",
                table: "tickets",
                columns: new[] { "author_id", "created" });

            migrationBuilder.CreateIndex(
                name: "IX_tickets_category_id_status",
                table: "tickets",
                columns: new[] { "category_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_tickets_priority",
                table: "tickets",
                column: "priority");

            migrationBuilder.CreateIndex(
                name: "IX_user_categories_category_id",
                table: "user_categories",
                column: "category_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticket_comments");

            migrationBuilder.DropTable(
                name: "ticket_history");

            migrationBuilder.DropTable(
                name: "user_categories");

            migrationBuilder.DropTable(
                name: "tickets");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "sla_rules");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
