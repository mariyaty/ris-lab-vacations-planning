using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sites",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sites", x => x.id);
                    table.UniqueConstraint("sites_name_key", x => x.name);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    full_name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    login = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.UniqueConstraint("users_login_key", x => x.login);
                    table.CheckConstraint("users_role_check", "\"role\" IN ('HRSpecialist', 'Planner', 'Manager')");
                });

            migrationBuilder.CreateTable(
                name: "vacation_requests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    site_id = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                    assignee_user_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vacation_requests", x => x.id);
                    table.UniqueConstraint("vacation_requests_number_key", x => x.number);
                    table.CheckConstraint("vacation_requests_description_check", "char_length(btrim(description)) BETWEEN 10 AND 500");
                    table.CheckConstraint("vacation_requests_status_check", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                    table.CheckConstraint("vacation_requests_title_check", "char_length(btrim(title)) BETWEEN 5 AND 80");
                    table.ForeignKey(
                        name: "FK_vacation_requests_sites_site_id",
                        column: x => x.site_id,
                        principalTable: "sites",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_vacation_requests_users_assignee_user_id",
                        column: x => x.assignee_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_vacation_requests_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_vacation_requests_created_by_user_id",
                table: "vacation_requests",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "vacation_requests_assignee_user_id_idx",
                table: "vacation_requests",
                column: "assignee_user_id");

            migrationBuilder.CreateIndex(
                name: "vacation_requests_created_at_idx",
                table: "vacation_requests",
                column: "created_at",
                descending: new[] { true });

            migrationBuilder.CreateIndex(
                name: "vacation_requests_site_id_idx",
                table: "vacation_requests",
                column: "site_id");

            migrationBuilder.CreateIndex(
                name: "vacation_requests_status_idx",
                table: "vacation_requests",
                column: "status");

            migrationBuilder.Sql("""
                ALTER TABLE vacation_requests
                    DROP CONSTRAINT "FK_vacation_requests_sites_site_id",
                    ADD CONSTRAINT vacation_requests_site_id_fkey
                        FOREIGN KEY (site_id) REFERENCES sites(id)
                        ON UPDATE CASCADE ON DELETE RESTRICT;

                ALTER TABLE vacation_requests
                    DROP CONSTRAINT "FK_vacation_requests_users_created_by_user_id",
                    ADD CONSTRAINT vacation_requests_created_by_user_id_fkey
                        FOREIGN KEY (created_by_user_id) REFERENCES users(id)
                        ON UPDATE CASCADE ON DELETE RESTRICT;

                ALTER TABLE vacation_requests
                    DROP CONSTRAINT "FK_vacation_requests_users_assignee_user_id",
                    ADD CONSTRAINT vacation_requests_assignee_user_id_fkey
                        FOREIGN KEY (assignee_user_id) REFERENCES users(id)
                        ON UPDATE CASCADE ON DELETE RESTRICT;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "vacation_requests");

            migrationBuilder.DropTable(
                name: "sites");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
