using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace airen.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Characters",
                columns: table => new
                {
                    character_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", nullable: true),
                    active = table.Column<bool>(type: "INTEGER", nullable: false),
                    voice_style = table.Column<string>(type: "TEXT", nullable: true),
                    bio_short = table.Column<string>(type: "TEXT", nullable: true),
                    linguistic_tics = table.Column<string>(type: "TEXT", nullable: true),
                    current_goal = table.Column<string>(type: "TEXT", nullable: true),
                    default_location = table.Column<string>(type: "TEXT", nullable: true),
                    visual_prompt_base = table.Column<string>(type: "TEXT", nullable: true),
                    negative_prompt = table.Column<string>(type: "TEXT", nullable: true),
                    posting_frequency_weight = table.Column<decimal>(type: "TEXT", nullable: false),
                    last_post_at = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Characters", x => x.character_id);
                });

            migrationBuilder.CreateTable(
                name: "Post_Histories",
                columns: table => new
                {
                    post_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    character_id = table.Column<int>(type: "INTEGER", nullable: false),
                    scene_title = table.Column<string>(type: "TEXT", nullable: true),
                    micro_event = table.Column<string>(type: "TEXT", nullable: true),
                    emotion = table.Column<string>(type: "TEXT", nullable: true),
                    caption = table.Column<string>(type: "TEXT", nullable: true),
                    image_prompt = table.Column<string>(type: "TEXT", nullable: true),
                    image_url = table.Column<string>(type: "TEXT", nullable: true),
                    status = table.Column<string>(type: "TEXT", nullable: true),
                    published_to = table.Column<string>(type: "TEXT", nullable: true),
                    continuity_location = table.Column<string>(type: "TEXT", nullable: true),
                    continuity_goal = table.Column<string>(type: "TEXT", nullable: true),
                    continuity_new_fact = table.Column<string>(type: "TEXT", nullable: true),
                    continuity_open_loop = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Post_Histories", x => x.post_id);
                });

            migrationBuilder.CreateTable(
                name: "Story_Seeds",
                columns: table => new
                {
                    seed_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    character_id = table.Column<int>(type: "INTEGER", nullable: false),
                    micro_event = table.Column<string>(type: "TEXT", nullable: true),
                    location = table.Column<string>(type: "TEXT", nullable: true),
                    emotion = table.Column<string>(type: "TEXT", nullable: true),
                    priority = table.Column<int>(type: "INTEGER", nullable: false),
                    used = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Story_Seeds", x => x.seed_id);
                });

            migrationBuilder.CreateTable(
                name: "Story_States",
                columns: table => new
                {
                    story_date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    global_phase = table.Column<string>(type: "TEXT", nullable: true),
                    current_conflict = table.Column<string>(type: "TEXT", nullable: true),
                    world_rules = table.Column<string>(type: "TEXT", nullable: true),
                    forbidden_facts = table.Column<string>(type: "TEXT", nullable: true),
                    visual_style_global = table.Column<string>(type: "TEXT", nullable: true),
                    last_global_event = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Story_States", x => x.story_date);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Characters");

            migrationBuilder.DropTable(
                name: "Post_Histories");

            migrationBuilder.DropTable(
                name: "Story_Seeds");

            migrationBuilder.DropTable(
                name: "Story_States");
        }
    }
}
